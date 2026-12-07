namespace Abdm.Calculation.BLL.Models
{
    public class Roadway
    {
        /// <summary>
        /// Максимальное возвышение профиля моста
        /// </summary>
        public double RoadHeight { get; set; }

        /// <summary>
        /// Сдвиг позиции по X координате. Если точки начинаются не в нуле по иксу, то сдвиг нужен для компенсации
        /// </summary>
        public double PositionShift { get; set; }

        /// <summary>
        /// Перечисления характеристик движения по всем возможным интервалам по шириине
        /// </summary>
        public required PassageIntervalRelative[] PassageIntervals { get; set; }
    }
}
