namespace TechAir_Backend_API.Services
{
    public interface ITechnicianAssignmentService
    {
        Task<AssignmentResult> AssignBestTechnicianAsync(int workOrderId);
    }
}