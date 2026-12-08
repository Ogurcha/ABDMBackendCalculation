using Abdm.Calculation.BLL.Interfaces;
using Abdm.Calculation.BLL.Models;
using Abdm.Calculation.Maths.Models;

namespace Abdm.Calculation.BLL.Services.SurfaceData
{
    public class PillarDataService : IPillarDataService
    {

        public void UpdateSurfaceDataFromPillarData(SurfaceDataDto? surface, PassageInterval[] passageIntervals)
        {
            if (surface?.StrainCalculationType != DAL.Enums.StrainCalculationTypeEnum.st70)
            {
                return;
            }
            var start = passageIntervals.Select(x => x.AbsolutePositionLeft).Min();

            var finish = passageIntervals.Select(x => x.AbsolutePositionRight).Max();

            surface.Points = surface.Points.SelectMany(p => new List<Vector3D>() { (start, p.Y, p.Z), (finish, p.Y, p.Z) }).ToArray();
            var triangles = new List<Vector3I>();
            for (var i = 0; i < surface.Points.Length - 2; i++)
            {
                triangles.Add((i, i + 1, i + 2));
            }
            surface.Triangles = triangles.ToArray();
        }

        public void UpdateSurfaceDataFromPillarData(Surface? surface, PassageInterval[] passageIntervals)
        {
            if (surface?.StrainCalculationType != DAL.Enums.StrainCalculationTypeEnum.st70)
            {
                return;
            }
            var start = passageIntervals.Select(x => x.AbsolutePositionLeft).Min();

            var finish = passageIntervals.Select(x => x.AbsolutePositionRight).Max();

            surface.SurfacePoints = surface.SurfacePoints.SelectMany(p => new List<Vector3D>() { (start, p.Y, p.Z), (finish, p.Y, p.Z) }).ToArray();
            var triangles = new List<Vector3I>();
            for (var i = 0; i < surface.SurfacePoints.Length - 2; i++)
            {
                triangles.Add((i, i + 1, i + 2));
            }
            surface.Triangles = triangles.ToArray();
        }
    }
}
