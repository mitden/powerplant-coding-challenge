namespace PowerplantPlan.Domain.Models;

    /// <summary>
    /// Représente une allocation de production pour une centrale spécifique.
    /// </summary>      
    public class ProductionPlanAllocation
     {   
        public string Name {  get; set; }    
        public double Power { get; set; }

    }