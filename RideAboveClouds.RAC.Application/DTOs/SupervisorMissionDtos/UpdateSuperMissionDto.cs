
namespace RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos
{
    public class UpdateSuperMissionDto
    {
        public int Id { get; set; }
        public string? Notes { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        public int TripId { get; set; }
        public int SupervisorId { get; set; }
    }
}
