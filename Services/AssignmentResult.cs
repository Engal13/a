namespace TechAir_Backend_API.Services
{
    public class AssignmentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? TechnicianId { get; set; }
        public string? TechnicianName { get; set; }
        public bool IsLead { get; set; }
    }
}