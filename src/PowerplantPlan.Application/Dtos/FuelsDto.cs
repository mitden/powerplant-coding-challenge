using System.Text.Json.Serialization;
namespace PowerplantPlan.Application.Dtos;
public class FuelsDto
    {
        [JsonPropertyName("gas(euro/MWh)")]
        public double GasInEuroPerMwh {  get; set; }
        [JsonPropertyName("kerosine(euro/MWh)")]
        public double KerosineInEuroPerMwh { get; set; }
        [JsonPropertyName("co2(euro/ton)")]
        public double Co2InEuroPerTon {  get; set; }
        [JsonPropertyName("wind(%)")]
        public double WindInPercent { get; set; }
    }