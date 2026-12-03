using System.Text.Json.Serialization;

namespace Abdm.Calculation.WebApi.RequestModels
{
    public class RoadwayRequestModel
    {
        /// <summary>
        /// Максимальное возвышение профиля моста
        /// </summary>
        [JsonPropertyName("road_height")]
        public double? RoadHeight { get; set; }

        /// <summary>
        /// Сдвиг позиции по X координате. Если точки начинаются не в нуле по иксу, то сдвиг нужен для компенсации
        /// </summary>
        [JsonPropertyName("position_shift")]
        public double? PositionShift { get; set; }

        /// <summary>
        /// Перечисления характеристик движения по всем возможным интервалам по шириине
        /// </summary>
        [JsonPropertyName("passage_intervals")]
        public PassageIntervalRequestModel[]? PassageIntervals { get; set; }
    }
}
