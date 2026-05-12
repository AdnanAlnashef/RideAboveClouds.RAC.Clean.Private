using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Application.DTOs.AreaDtos
{
    public class AreaDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int GovernorateId { get; set; }
        public GovernorateDto? Governorate { get; set; }
    }
}
