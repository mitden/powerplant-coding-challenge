using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using PowerplantPlan.Application.Dtos;

namespace PowerplantPlan.IntegrationTests;

public class ProductionPlanIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductionPlanIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Compute_WithPayload3_ShouldReturnCorrectAllocations()
    {
        //Arrange 
        var payloadJson = """
        {
            "load": 910,
            "fuels": {
                "gas(euro/MWh)": 13.4,
                "kerosine(euro/MWh)": 50.8,
                "co2(euro/ton)": 20,
                "wind(%)": 60
            },
            "powerplants": [
                { "name": "gasfiredbig1", "type": "gasfired", "efficiency": 0.53, "pmin": 100, "pmax": 460 },
                { "name": "gasfiredbig2", "type": "gasfired", "efficiency": 0.53, "pmin": 100, "pmax": 460 },
                { "name": "gasfiredsomewhatsmaller", "type": "gasfired", "efficiency": 0.37, "pmin": 40, "pmax": 210 },
                { "name": "tj1", "type": "turbojet", "efficiency": 0.3, "pmin": 0, "pmax": 16 },
                { "name": "windpark1", "type": "windturbine", "efficiency": 1, "pmin": 0, "pmax": 150 },
                { "name": "windpark2", "type": "windturbine", "efficiency": 1, "pmin": 0, "pmax": 36 }
            ]
        }
        """;

        // Act 
        var response = await _client.PostAsJsonAsync("/productionplan",
            JsonSerializer.Deserialize<object>(payloadJson));

        //Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<List<ProductionPlanAllocationDto>>();

  
        result.Should().HaveCount(6);
        result.First(a => a.Name == "windpark1").Power.Should().Be(90.0d);
        result.First(a => a.Name == "gasfiredbig1").Power.Should().Be(460.0d);

        result.Sum(a => a.Power).Should().Be(910);
    }
}
