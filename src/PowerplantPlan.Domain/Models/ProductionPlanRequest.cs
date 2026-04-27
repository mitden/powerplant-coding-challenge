namespace PowerplantPlan.Domain.Models;
public class ProductionPlanRequest
    {

    public ProductionPlanRequest(double load, Fuels fuels, List<Powerplant> powerplants)
    {
        Load = load;
        Fuels = fuels;
        Powerplants = powerplants;
    }

    public ProductionPlanRequest()
    {
    }

    public double Load { get; set; }
        public Fuels Fuels { get; set; }      
        public List<Powerplant> Powerplants { get; set; }

    }
