using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.PenaltyDtos
{
    public class CreatePenaltyDto
    {
        public PenaltyType PenaltyType { get; set; }
        public int UserId { get; set; }
    }
}
