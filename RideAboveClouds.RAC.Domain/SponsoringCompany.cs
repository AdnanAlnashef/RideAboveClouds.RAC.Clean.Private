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
    public class SponsoringCompany : BaseEntity
    {
        public string CompanyName { get; private set; }
        public string Address { get; private set; }
        public string EmailOfficial { get; private set; }
        public string TaxNumber { get; private set; }
        public string CommercialRegistrationNumber { get; private set; }
        public int CompanyActorId { get; private set; }
        [ForeignKey("CompanyActorId")]
        public User CompanyActor { get; private set; }
        public SponsoringCompany(
     string companyName,
     string address,
     string emailOfficial,
     string taxNumber,
     string commercialRegistrationNumber,
     int companyActorId,
     User companyActor)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new DomainException("Company name cannot be empty.");

            if (string.IsNullOrWhiteSpace(address))
                throw new DomainException("Address cannot be empty.");

            if (string.IsNullOrWhiteSpace(emailOfficial))
                throw new DomainException("Email cannot be empty.");

            if (string.IsNullOrWhiteSpace(taxNumber))
                throw new DomainException("Tax number cannot be empty.");

            if (string.IsNullOrWhiteSpace(commercialRegistrationNumber))
                throw new DomainException("Commercial registration number cannot be empty.");

            if (companyActorId <= 0)
                throw new DomainException("CompanyActorId must be greater than 0.");

            if (companyActor is null)
                throw new DomainException("CompanyActor cannot be null.");

            if (companyActor.Id != companyActorId)
                throw new DomainException("CompanyActorId does not match User entity.");

            CompanyName = companyName.Trim();
            Address = address.Trim();
            EmailOfficial = emailOfficial.Trim();
            TaxNumber = taxNumber.Trim();
            CommercialRegistrationNumber = commercialRegistrationNumber.Trim();

            CompanyActorId = companyActorId;
            CompanyActor = companyActor;
        }
    }
}
