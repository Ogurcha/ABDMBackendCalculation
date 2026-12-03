using Abdm.Calculation.BLL.Enums;

namespace Abdm.Calculation.BLL.Models
{
    public class PassageIntervalRelative
    {
        /// <summary>
        /// Общая ширина интервала
        /// </summary>
        public double TotalWidth { get; set; }

        /// <summary>
        /// Относительное положение начала интервала
        /// </summary>
        public double RelativePositionLeft { get; set; }

        /// <summary>
        /// Относительное положение конца интервала
        /// </summary>
        public double RelativePositionRight { get; set; }

        /// <summary>
        /// Ширина полосы безопасности слева
        /// </summary>
        public double SafetyLineLeft { get; set; }

        /// <summary>
        /// Ширина полосы безопасности справа
        /// </summary>
        public double SafetyLineRight { get; set; }

        /// <summary>
        /// Количество полос движения на данном интервале
        /// </summary>
        public int LaneCount { get; set; }

        /// <summary>
        /// Тип движения на интервале
        /// </summary>
        public PassageIntervalTypeEnum Type { get; set; }
    }
}
