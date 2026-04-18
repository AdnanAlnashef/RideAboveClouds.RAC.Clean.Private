using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class Shope : BaseEntity
    {
        public string Name { get; private set; }
        public double Longitude { get; private set; }
        public double Latitude { get; private set; }
        public string PhoneNumber { get; private set; }
        public string? LinksSocialMedia { get; private set; }
        public string? LogoUrl { get; private set; }
        public string? ShopePhoto { get; private set; }
        public int AreaId { get; private set; }
        [ForeignKey("AreaId")]
        public Area Area { get; private set; }
        public Shope(
            string name,
            double longitude,
            double latitude,
            string phoneNumber,
            string? linksSocialMedia,
            string? logoUrl,
            string? shopePhoto,
            int areaId,
            Area area)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Shop name cannot be empty.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new DomainException("Phone number cannot be empty.");

            if (longitude < -180 || longitude > 180)
                throw new DomainException("Longitude must be between -180 and 180.");

            if (latitude < -90 || latitude > 90)
                throw new DomainException("Latitude must be between -90 and 90.");

            if (areaId <= 0)
                throw new DomainException("AreaId must be greater than 0.");

            if (area is null)
                throw new DomainException("Area cannot be null.");

            if (area.Id != areaId)
                throw new DomainException("AreaId does not match Area entity.");

            Name = name.Trim();
            Longitude = longitude;
            Latitude = latitude;
            PhoneNumber = phoneNumber.Trim();

            LinksSocialMedia = string.IsNullOrWhiteSpace(linksSocialMedia)
                ? null
                : linksSocialMedia.Trim();

            LogoUrl = string.IsNullOrWhiteSpace(logoUrl)
                ? null
                : logoUrl.Trim();

            ShopePhoto = string.IsNullOrWhiteSpace(shopePhoto)
                ? null
                : shopePhoto.Trim();

            AreaId = areaId;
            Area = area;
        }

    }
}
