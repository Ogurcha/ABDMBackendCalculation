using System.Text.Json.Serialization;

namespace Abdm.Calculation.WebApi.RequestModels
{
    /// <summary>
    /// Описание движения участка дороге в определённом интервале (по ширине)
    /// </summary>
    public class PassageIntervalRequestModel
    {
        /// <summary>
        /// Общая ширина интервала
        /// </summary>
        [JsonPropertyName("b_gab")]
        public double BGab { get; set; }

        /// <summary>
        /// Ограждение слева
        /// </summary>
        [JsonPropertyName("b_ogr_l")]
        public double? Bogrl { get; set; }

        /// <summary>
        /// Ограждение справа
        /// </summary>
        [JsonPropertyName("b_ogr_r")]
        public double? Bogrr { get; set; }

        /// <summary>
        /// Полоса безопасности слева
        /// </summary>
        [JsonPropertyName("b_lp")]
        public double? Blp { get; set; }

        /// <summary>
        /// Полоса безопасности справа
        /// </summary>
        [JsonPropertyName("b_pb")]
        public double? Bpb { get; set; }

        /// <summary>
        /// Количество полос движения на данном интервале
        /// </summary>
        [JsonPropertyName("k_polos")]
        public int Kpolos { get; set; }

        /// <summary>
        /// Тип движения на интервале
        /// </summary>
        [JsonPropertyName("w_proezd")]
        public int Wproezd { get; set; }
    }
}
