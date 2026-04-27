namespace PowerplantPlan.Domain.Models;

    public class Fuels
    {

    public Fuels()
    {
    }
    public Fuels(double gasInEuroPerMwh, double kerosineInEuroPerMwh, double co2InEuroPerTon, double windInPercent)
    {
        GasInEuroPerMwh = gasInEuroPerMwh;
        KerosineInEuroPerMwh = kerosineInEuroPerMwh;
        Co2InEuroPerTon = co2InEuroPerTon;
        WindInPercent = windInPercent;
    }
 

    public double GasInEuroPerMwh {  get; set; }
        public double KerosineInEuroPerMwh { get; set; }
        public double Co2InEuroPerTon {  get; set; }      
        public double WindInPercent { get; set; }
    }