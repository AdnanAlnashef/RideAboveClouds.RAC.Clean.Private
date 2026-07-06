namespace RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos
{
    public class CreateBanRiderRequestDto
    {
        public string Reason { get; set; }
        public int RiderId { get; set; }
        public int SupervisorId { get; set; }
    }
}
