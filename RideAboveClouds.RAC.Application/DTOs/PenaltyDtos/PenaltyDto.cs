using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Application.DTOs.PenaltyDtos
{
    public class PenaltyDto
    {
        public int Id { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool Status { get; set; }
        public PenaltyType PenaltyType { get; set; }
        public int UserId { get; set; }
        public UserDto User { get; set; }
    }
}
