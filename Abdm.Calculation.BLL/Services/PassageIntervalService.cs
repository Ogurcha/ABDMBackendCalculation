using Abdm.Calculation.BLL.Interfaces;
using Abdm.Calculation.BLL.Models;
using Abdm.Calculation.DAL.Interfaces;
using Mapster;

namespace Abdm.Calculation.BLL.Services
{
    public class PassageIntervalService(IPassageIntervalRepository passageIntervalRepository) : IPassageIntervalService
    {
        /// <summary>
        /// Возвращает абсолютные значения  интервалов для данного иссо
        /// </summary>
        public async Task<PassageInterval[]> GetPassageIntervals(long issoId, 
            double globalPositionShift, 
            CancellationToken cancellationToken)
        {
            var queryResult = await passageIntervalRepository.GetPassageIntervals(issoId, cancellationToken);
            var passageIntervals = queryResult.Adapt<PassageIntervalRelative[]>();

            return PassageIntervalService.GetPassageIntervals(passageIntervals, globalPositionShift).ToArray();
        }

        public static IEnumerable<PassageInterval> GetPassageIntervals(PassageIntervalRelative[] passageIntervalRelative, double globalPositionShift)
        {
            var passageIntervals = FilterIntervals(passageIntervalRelative);

            double rightSideExtraShift = default;
            var right = passageIntervals.Where(x => x.Type == Enums.PassageIntervalTypeEnum.RightInterval).FirstOrDefault();
            if (right != null)
            {
                var fenceSize = right.RelativePositionLeft;
                var leftSideSize = passageIntervals.Where(x => x.Type == Enums.PassageIntervalTypeEnum.LeftInterval)
                    .First().TotalWidth;
                rightSideExtraShift = fenceSize + leftSideSize;
            }

            foreach (var intervalModel in passageIntervals)
            {
                if (intervalModel.Type != Enums.PassageIntervalTypeEnum.RightInterval)
                {
                    yield return new PassageInterval
                    {
                        TotalWidth = intervalModel.TotalWidth,
                        AbsolutePositionLeft = globalPositionShift,
                        AbsolutePositionRight = globalPositionShift + intervalModel.TotalWidth,
                        SafetyLineLeft = intervalModel.SafetyLineLeft,
                        SafetyLineRight = intervalModel.SafetyLineRight,
                        LaneCount = intervalModel.LaneCount,
                        Type = intervalModel.Type,
                    };

                }
                else
                {
                    yield return new PassageInterval
                    {
                        TotalWidth = intervalModel.TotalWidth,
                        AbsolutePositionLeft = globalPositionShift + rightSideExtraShift,
                        AbsolutePositionRight = globalPositionShift + rightSideExtraShift + intervalModel.TotalWidth,
                        SafetyLineLeft = intervalModel.SafetyLineLeft,
                        SafetyLineRight = intervalModel.SafetyLineRight,
                        LaneCount = intervalModel.LaneCount,
                        Type = intervalModel.Type,
                    };
                }
            }
        }

        /// <summary>
        /// Фильтрация, чтобы избавиться от дублей:
        /// в бд странно хранятся интервалы. 
        /// Один и тот же промежуток может быть записан два раза
        /// (Как одинарный интервал и как сумма двух интервалов). 
        /// Есть догадка, что дубли связаны с тем, 
        /// что если интервал содержит две полосы 
        /// и на нем нет ограждений, то этот интервал 
        /// можно использовать как двуполосное движение 
        /// для маленьких машин, так и однополосное для больших
        /// </summary>
        private static PassageIntervalRelative[] FilterIntervals(PassageIntervalRelative[]? passageIntervals)
        {
            if (passageIntervals?.Any() != true)
            {
                return [];
            }
            var left = passageIntervals.Where(x => x.Type == Enums.PassageIntervalTypeEnum.LeftInterval);
            var right = passageIntervals.Where(x => x.Type == Enums.PassageIntervalTypeEnum.RightInterval);
            var whole = passageIntervals.Where(x => x.Type == Enums.PassageIntervalTypeEnum.WholeInterval);
            if (
                left.Count() > 0 && 
                left.Count() == right.Count()
                )
            {
                return left.Concat(right).ToArray();
            }
            return whole.ToArray();
        }
    }
}
