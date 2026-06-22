using RideAboveClouds.RAC.Application.DTOs.TripDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos
{
    public class SupervisorMissionDto
    {
        public int Id { get; set; }
        public string? Notes { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        public int TripId { get; set; }
        public TripDto Trip { get; set; }
        public int SupervisorId { get; set; }
        public UserDto Supervisor { get; set; }
        public int AdminId { get; set; }
        public UserDto Admin { get; set; }
    }
}
