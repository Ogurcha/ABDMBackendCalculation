using System.Diagnostics.CodeAnalysis;
using Abdm.Calculation.BLL.Helpers;
using Abdm.Calculation.BLL.Interfaces;
using Abdm.Calculation.BLL.Models;
using Abdm.Calculation.BLL.Models.DataTransfer;
using Abdm.Calculation.BLL.Services;
using Abdm.Calculation.BLL.Services.LowLevelCalculation;
using Abdm.Calculation.Graphics;
using Abdm.Calculation.Maths.Helpers;
using Abdm.Calculation.Maths.Models;
using Abdm.Calculation.SteelConcrete.Models;
using Mapster;

namespace Abdm.Calculation.BLL.Coordinators
{
    /// <summary>
    /// Базовый координатор по прокатке ТС по поверхности влияния.
    /// </summary>
    public class BaseVehicleRollingCalculationCoordinator(IPassageIntervalService passageIntervalManager,
        ISurfaceDataService surfaceDataService,
        IMeshManager meshManager,
        IRoadRulesFactory roadRulesFactory,
        IStrainResultService strainResultService,
        ISymmetryService symmetryService,
        IMaterialService materialService,
        ICoefficientProviderFactory coefficientProviderFactory,
        IEnumerable<IProfileYZService> profileYZServices,
        IEnumerable<IVehicleStrainProvider> vehicleStrainProviders,
        IEnumerable<IVehicleTrajectoryManager> vehicleTrajectoryManagers,
        IEqualityComparer<double> doubleEqualityComparer
        ) : IBaseVehicleRollingCalculationCoordinator
    {
        private const string meshErrorMessage = "Mesh construction failed";
        private const string noIntersectionsErrorMessage = "Mesh has no intersections in given passage intervals";
        private const string passageIntervalErrorMessage = "Passage intervals for this isso have not been found";
        private const string surfaceDataNotFoundErrorMessage = "Surface data for given isso and checkpoint was not found";
        private const string roadRulesNotFoundErrorMessage = "Road rules for given load were not found";

        public async Task<ResultMonad<VehicleRollingBigModel>> PrepareDataModel(
            [DisallowNull] PassTypeCalculationParameters data,
            bool? IsMirroredByZ,
            CancellationToken cancellationToken)
        {
            var validateResult = await ValidationProcessTemp(data, IsMirroredByZ, doubleEqualityComparer, cancellationToken);
            if (!validateResult.IsSuccess)
            {
                return new ResultMonad<VehicleRollingBigModel>(validateResult.Exception!);
            }

            var roadRulesNullable = roadRulesFactory.CreateRoadRuleStrategy(data.LoadSchema.Type, data.LoadSchema.Id, data.Snip);
            if (roadRulesNullable is not RoadRule[] roadRules)
            {
                return new ResultMonad<VehicleRollingBigModel>(new Exception(roadRulesNotFoundErrorMessage));
            }

            var dataModel = data.Adapt<VehicleRollingSmallModel>();
            DataModelFixer.Fix(dataModel, data);
            dataModel.Load.IsSymmetric = symmetryService.IsLoadSymmetric(dataModel.Load);
            dataModel.Load.ActualDirection = symmetryService.CalculateDirection(dataModel.Load.IsSymmetric, data.Direction);
            dataModel.Load.WheelOffsetsMap = PassTypeFormulas.DistanceBetweenTrajectoryCenterAndAxles(dataModel.Load.Axles);
            dataModel.Load.MassCenterPosition = PassTypeFormulas.MassCenterPosition(dataModel.Load.Axles);
            dataModel.CoefficientProvider = coefficientProviderFactory.GetStrainProvider(data.Snip, dataModel.Load.Type);
            if (dataModel.Surface.StrainTypeSpecificData is SteelConcreteData steelConcreteData)
            {
                steelConcreteData.SteelConcreteParameters = data.Surface.Adapt<IssoSteelConcreteParameters>();
            }

            var mesh = meshManager.GetMeshFromPoints(
                data.Surface.SurfacePoints,
                data.Surface.Triangles,
                out Vector3I[]? trianglesToCache,
                IsMirroredByZ == true);
            if (mesh?.Data?.DistinctXs == null)
            {
                return new ResultMonad<VehicleRollingBigModel>(new Exception(meshErrorMessage));
            }

            var secondaryMesh = IsMirroredByZ == null
                ? meshManager.GetMeshFromPoints(
                data.Surface.SurfacePoints,
                trianglesToCache ?? data.Surface.Triangles,
                out _,
                true)
                : null;

            return new ResultMonad<VehicleRollingBigModel>(new VehicleRollingBigModel
            {
                Data = dataModel,
                Intervals = PassageIntervalService.GetPassageIntervals(data.Roadway.PassageIntervals, data.Roadway.PositionShift).ToArray(),
                RoadRules = roadRules,
                Mesh = mesh,
                SecondaryMesh = secondaryMesh,
                TrianglesToCache = trianglesToCache,
            });
        }

        public ResultMonad<VehicleRollingResult> RollAndGetStrainResult(
            [DisallowNull] VehicleRollingBigModel dataModel,
            CancellationToken cancellationToken)
        {
            var intervalModels = new List<IntervalModel>();

            var doSlabCalculation = dataModel.Data.Surface.StrainCalculationGroupType == Enums.StrainCalculationGroupTypeEnum.Slab;
            var requiredTrafficJamStrainCalculaton = dataModel.RoadRules.Any(r => r.DoTrafficJamLoadCalculation);

            IProfileYZService profileYZService;
            IVehicleTrajectoryManager vehicleTrajectoryManager;
            IVehicleStrainProvider vehicleStrainProvider;
            if (doSlabCalculation || requiredTrafficJamStrainCalculaton)
            {
                profileYZService = profileYZServices.Where(x => x is ProfileYZServiceVolumetric).First();
                vehicleTrajectoryManager = vehicleTrajectoryManagers.Where(x => x is VehicleTrajectoryManagerVolumetric).First();
                vehicleStrainProvider = vehicleStrainProviders.Where(x => x is VehicleStrainProviderVolumetric).First();
                ((VehicleStrainProviderVolumetric)vehicleStrainProvider).DoWheelStrainCalcVolumetric = doSlabCalculation;
            }
            else
            {
                profileYZService = profileYZServices.Where(x => x is ProfileYZService).First();
                vehicleTrajectoryManager = vehicleTrajectoryManagers.Where(x => x is VehicleTrajectoryManager).First();
                vehicleStrainProvider = vehicleStrainProviders.Where(x => x is VehicleStrainProvider).First();
            }
            dataModel.Data.VehicleStrainProvider = vehicleStrainProvider;
            if (!doSlabCalculation)
            {
                dataModel.Data.Surface.RoadCoatSize = 0;
            }

            foreach (var interval in dataModel.Intervals)
            {
                var intervalModel = vehicleTrajectoryManager.GetIntervalModel(dataModel, interval, doSlabCalculation, profileYZService);
                if (intervalModel.Trajectories?.Any() != true)
                {
                    return new ResultMonad<VehicleRollingResult>(new Exception(noIntersectionsErrorMessage));
                }
                intervalModels.Add(intervalModel);
            }

            var strainResults = strainResultService.GetStrainResults(dataModel, intervalModels);

            return new ResultMonad<VehicleRollingResult>(new VehicleRollingResult() { 
                DataModel = dataModel, 
                StrainResults = strainResults
            });
        }

        private async Task<ResultMonad<object>> ValidationProcessTemp(
            [DisallowNull] PassTypeCalculationParameters data,
            bool? IsMirroredByZ,
            IEqualityComparer<double> equalityComparer,
            CancellationToken cancellationToken)
        {
            var intervals = await passageIntervalManager.GetPassageIntervals(data.IssoId,
                data.Roadway.PositionShift, cancellationToken);
            if (intervals?.Any() != true)
            {
                return new ResultMonad<object>(new Exception(passageIntervalErrorMessage));
            }
            var surfaceDataContainer = await surfaceDataService.GetSurfaceData(data.IssoId, data.CheckPointNumber, intervals, cancellationToken);
            var surface = surfaceDataContainer?.Result;
            if (surface?.Triangles == null || !(surfaceDataContainer?.IsSuccess == true))
            {
                var surfaceDataException = new ResultMonad<object>(new Exception(surfaceDataNotFoundErrorMessage));
                if (surfaceDataContainer?.Exception != null)
                {
                    surfaceDataException.AddException(surfaceDataContainer.Exception);
                }
                return surfaceDataException;
            }
            var material = await materialService.GetMaterial(
                (int)data.IssoId,
                surface.SubstructureId,
                surface.CheckPointType,
                cancellationToken);

            if (!PassageIntervalService.GetPassageIntervals(data.Roadway.PassageIntervals, data.Roadway.PositionShift).SequenceEqual(intervals, new PassageIntervalEqualityComparer(doubleEqualityComparer)))
            {
                return new ResultMonad<object>(new Exception("PassageIntervalsAreWrong"));
            }
            if (data.Surface.CheckPointType != surface?.CheckPointType)
            {
                return new ResultMonad<object>(new Exception("CheckPointType"));
            }
            if (data.Surface.StrainCalculationType != surface?.StrainCalculationType)
            {
                return new ResultMonad<object>(new Exception("StrainCalculationType"));
            }
            if (!equalityComparer.Equals(data.Surface.Lambda, surface?.Lambda ?? 0))
            {
                return new ResultMonad<object>(new Exception("Lambda"));
            }
            if (data.Surface.SubstructureId != surface?.SubstructureId)
            {
                return new ResultMonad<object>(new Exception("SubstructureId"));
            }
            if (data.Surface.MaterialRaw.MaterialType != material?.MaterialType)
            {
                return new ResultMonad<object>(new Exception("MaterialType"));
            }
            if (data.Surface.Triangles != null && !data.Surface.Triangles.SequenceEqual(surface.Triangles))
            {
                return new ResultMonad<object>(new Exception("Triangles"));
            }
            if (!data.Surface.SurfacePoints.SequenceEqual(surface.Points))
            {
                return new ResultMonad<object>(new Exception("SurfacePoints"));
            }
            return new ResultMonad<object>(new object());
        }
    }

    public class PassageIntervalEqualityComparer : IEqualityComparer<PassageInterval>
    {
        private readonly IEqualityComparer<double> _doubleEqualityComparer;

        public PassageIntervalEqualityComparer(IEqualityComparer<double>? doubleEqualityComparer = null)
        {
            _doubleEqualityComparer = doubleEqualityComparer ?? new DoubleEqualityComparer();
        }

        public bool Equals(PassageInterval? x, PassageInterval? y)
        {
            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return _doubleEqualityComparer.Equals(x.TotalWidth, y.TotalWidth)
                && _doubleEqualityComparer.Equals(x.AbsolutePositionLeft, y.AbsolutePositionLeft)
                && _doubleEqualityComparer.Equals(x.AbsolutePositionRight, y.AbsolutePositionRight)
                && _doubleEqualityComparer.Equals(x.SafetyLineLeft, y.SafetyLineLeft)
                && _doubleEqualityComparer.Equals(x.SafetyLineRight, y.SafetyLineRight)
                && x.LaneCount == y.LaneCount
                && x.Type == y.Type;
        }

        public int GetHashCode([DisallowNull] PassageInterval obj)
        {
            var hash = new HashCode();
            hash.Add(obj.TotalWidth, _doubleEqualityComparer);
            hash.Add(obj.AbsolutePositionLeft, _doubleEqualityComparer);
            hash.Add(obj.AbsolutePositionRight, _doubleEqualityComparer);
            hash.Add(obj.SafetyLineLeft, _doubleEqualityComparer);
            hash.Add(obj.SafetyLineRight, _doubleEqualityComparer);
            hash.Add(obj.LaneCount);
            hash.Add(obj.Type);
            return hash.ToHashCode();
        }
    }
}
