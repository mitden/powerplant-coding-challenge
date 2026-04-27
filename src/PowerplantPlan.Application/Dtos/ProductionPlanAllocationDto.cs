using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PowerplantPlan.Application.Dtos;
public class ProductionPlanAllocationDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("p")]
    public double Power { get; set; }
}