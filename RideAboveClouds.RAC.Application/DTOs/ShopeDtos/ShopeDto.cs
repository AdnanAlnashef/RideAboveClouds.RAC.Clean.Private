using RideAboveClouds.RAC.Application.DTOs.AreaDtos;

namespace RideAboveClouds.RAC.Application.DTOs.ShopeDtos
{
    public class ShopeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Guid Code { get; set; }
        public string? LinksSocialMedia { get; set; }
        public string? LogoUrl { get; set; }
        public string? ShopePhoto { get; set; }
        public int AreaId { get; set; }
        public AreaDto Area { get; set; }
    }
}
