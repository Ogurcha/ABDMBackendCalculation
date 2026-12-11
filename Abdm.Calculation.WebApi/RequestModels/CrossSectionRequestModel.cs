using System.Text.Json.Serialization;

namespace Abdm.Calculation.WebApi.RequestModels
{
    public class CrossSectionRequestModel
    {
        [JsonPropertyName("rectangles")]
        public RectangleRequestModel[] Rectangles { get; set; }

        [JsonPropertyName("corners")]
        public CornerRequestModel[] Corners { get; set; }
    }

    public class RectangleRequestModel
    {
        [JsonPropertyName("width")]
        public double Width { get; set; }

        [JsonPropertyName("height")]
        public double Height { get; set; }

        [JsonPropertyName("dHeight")]
        public double DHeight { get; set; }

        [JsonPropertyName("material")]
        public int Material { get; set; }

        [JsonPropertyName("ar")]
        public double Ar { get; set; }

        [JsonPropertyName("dYr")]
        public double DYr { get; set; }

    }

    public class CornerRequestModel
    {
        [JsonPropertyName("width")]
        public double Width { get; set; }

        [JsonPropertyName("height")]
        public double Height { get; set; }

        [JsonPropertyName("h2")]
        public double H2 { get; set; }

        [JsonPropertyName("location")]
        public int Location { get; set; }
    }
}
