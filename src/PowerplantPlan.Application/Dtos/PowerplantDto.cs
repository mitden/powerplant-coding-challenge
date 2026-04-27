using PowerplantPlan.Domain.Enums;
using System.Text.Json.Serialization;

namespace PowerplantPlan.Application.Dtos;

public class PowerplantDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PowerplantType Type { get; set; }
    [JsonPropertyName("efficiency")]
    public double Efficiency { get; set; }
    [JsonPropertyName("pmin")]
    public double Pmin { get; set; }
    [JsonPropertyName("pmax")]
    public double Pmax { get; set; }
}