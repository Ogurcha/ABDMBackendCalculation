using System.Text.Json.Serialization;

namespace Abdm.Calculation.WebApi.RequestModels
{
    public class MaterialRequestModel
    {
        /// <summary>
        /// MaterialType
        /// </summary>
        [JsonPropertyName("c_mpsbm")]
        public int? Cmpsbm { get; set; }

        /// <summary>
        /// StaticSystemType
        /// </summary>
        [JsonPropertyName("c_sistps")]
        public int? Csistps { get; set; }

        /// <summary>
        /// SuperStructureType
        /// </summary>
        [JsonPropertyName("c_typps")]
        public int? Ctypps { get; set; }

        /// <summary>
        /// MaterialType
        /// </summary>
        [JsonPropertyName("c_matop")]
        public int? Cmatop { get; set; }

        /// <summary>
        /// PillarType
        /// </summary>
        [JsonPropertyName("c_typop")]
        public int? Ctypop { get; set; }
    }
}
