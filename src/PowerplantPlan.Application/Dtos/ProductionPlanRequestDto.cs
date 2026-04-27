using System.Text.Json.Serialization;
namespace PowerplantPlan.Application.Dtos;
public class ProductionPlanRequestDto
    {
        [JsonPropertyName("load")]
        public double Load { get; set; }
        [JsonPropertyName("fuels")]
        public FuelsDto Fuels { get; set; }
        [JsonPropertyName("powerplants")]
        public List<PowerplantDto> Powerplants { get; set; }

    }
