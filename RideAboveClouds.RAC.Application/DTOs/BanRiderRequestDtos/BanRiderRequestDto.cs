using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos
{
    public class BanRiderRequestDto
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
        
        public int RiderId { get; set; }
        public UserDto Rider { get; set; }
        
        public int SupervisorId { get; set; }
        public UserDto Supervisor { get; set; }
        
        public int AdminId { get; set; }
        public UserDto Admin { get; set; }
    }
}
