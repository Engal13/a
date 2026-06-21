namespace TechAir_Backend_API.DTO
{
    public class MaintenancePlanDTO
    {
        public int Id { get; set; }

        public string Name {get; set;} = string.Empty;

        public int FrequencyInDays { get; set; } 
        
        public DateTime? LastMaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
    }
    
}