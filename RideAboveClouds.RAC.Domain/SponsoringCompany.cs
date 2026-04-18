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
        public User CompanyActor { get; set; }

        public void AddCompanyActorId(int id)
        {
            if (id <= 0)
                throw new NegativeException("Company Actor Id ");

            CompanyActorId = id;
        }

        public SponsoringCompany(
             string companyName,
             string address,
             string emailOfficial,
             string taxNumber,
             string commercialRegistrationNumber,
             int companyActorId)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new RequiredException("Company.");

            if (string.IsNullOrWhiteSpace(address))
                throw new RequiredException("Address.");

            if (string.IsNullOrWhiteSpace(emailOfficial))
                throw new RequiredException("Email.");

            if (string.IsNullOrWhiteSpace(taxNumber))
                throw new RequiredException("Tax number.");

            if (string.IsNullOrWhiteSpace(commercialRegistrationNumber))
                throw new RequiredException("Commercial.");

            if (companyActorId <= 0)
                throw new NegativeException("Company Actor Id ");

            CompanyName = companyName.Trim();
            Address = address.Trim();
            EmailOfficial = emailOfficial.Trim();
            TaxNumber = taxNumber.Trim();
            CommercialRegistrationNumber = commercialRegistrationNumber.Trim();

            CompanyActorId = companyActorId;
        }
    }
}
