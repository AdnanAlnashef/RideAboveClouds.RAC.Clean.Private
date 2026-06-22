
namespace RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos
{
    public class CreateSupervisorMissionDto
    {
        public string? Notes { get; set; }
        public int TripId { get; set; }
        public int SupervisorId { get; set; }
        public int AdminId { get; set; }
    }
}
