using PowerplantPlan.Application.Dtos;
using PowerplantPlan.Application.Interfaces;
using PowerplantPlan.Application.mapper;
using PowerplantPlan.Application.Services;
using PowerplantPlan.Domain.Enums;
using PowerplantPlan.Domain.Exceptions;
using PowerplantPlan.Domain.Models;
using System.Text.Json;


namespace PowerplantPlan.UnitTests;

public class ProductionPlanServiceTests
{
    private readonly IProductionPlanService _productionPlanService;

    public ProductionPlanServiceTests()
    {
        
        _productionPlanService = new ProductionPlanService();
    }

    [Fact]
    public void ComputePowerPLanProductionShloudReturnEmptyListIfTheRequestIsNull()
    {
        // Arrange
        IList<ProductionPlanAllocation> expectedResult = new List<ProductionPlanAllocation>();

        // Act
        var result = _productionPlanService.ComputePowerPLanProduction(null);

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void ComputePowerPLanProductionWIthPayload3ShloudReturnResponse3()
    {
        // Arrange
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

        var responseJson = """
        [
            { "name": "windpark1", "p": 90.0 },
            { "name": "windpark2", "p": 21.6 },
            { "name": "gasfiredbig1", "p": 460.0 },
            { "name": "gasfiredbig2", "p": 338.4 },
            { "name": "gasfiredsomewhatsmaller", "p": 0.0 },
            { "name": "tj1", "p": 0.0 }
        ]
        """;

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var payload = JsonSerializer.Deserialize<ProductionPlanRequestDto>(payloadJson, options);
        var expectedResult = JsonSerializer.Deserialize<IList<ProductionPlanAllocationDto>>(responseJson, options);

        // Act
        var result = _productionPlanService.ComputePowerPLanProduction(payload.ToDomain()).ToList();

        // Assert


        for (int i = 0; i < expectedResult.Count; i++)
        {
            Assert.Equal(expectedResult[i].Name, result[i].Name);          
            Assert.Equal(expectedResult[i].Power, result[i].Power, precision: 1);
        }
    }

    [Fact]
    public void Should_Throw_Exception_When_Load_Is_Too_High()
    {
        // Arrange
        var payload = new ProductionPlanRequest(
            load: 9999, 
            fuels: new Fuels { GasInEuroPerMwh = 10d, KerosineInEuroPerMwh = 50d, Co2InEuroPerTon = 20d, WindInPercent = 100d },
            powerplants: new List<Powerplant> {
            new Powerplant { Name = "small", Type = PowerplantType.GasFired, Pmax = 100, Efficiency = 1 }
            }
        );

        // Act & Assert
        Assert.Throws<InsufficientCapacityException>(() =>
            _productionPlanService.ComputePowerPLanProduction(payload));
    }
}
