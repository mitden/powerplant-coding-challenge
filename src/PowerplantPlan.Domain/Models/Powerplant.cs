using PowerplantPlan.Domain.Enums;


namespace PowerplantPlan.Domain.Models;

public class Powerplant
{

    public Powerplant()
    {
    }
    public Powerplant(string name, PowerplantType type, double efficiency, double pmin, double pmax)
    {
        Name = name;
        Type = type;
        Efficiency = efficiency;
        Pmin = pmin;
        Pmax = pmax;
    }

    public string Name { get; set; }
    public PowerplantType Type { get; set; }
    public double Efficiency { get; set; }
    public double Pmin { get; set; }
    public double Pmax { get; set; }
}