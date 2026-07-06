namespace RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos
{
    public class UpdateBanRiderRequestDto
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string? ReasonForReject { get; set; }
    }
}
