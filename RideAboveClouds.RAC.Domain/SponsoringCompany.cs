using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public SponsoringCompany(string companyName,string Address,string EmailOfficial,string taxNumber ,string commercialRegistrationNumber,
            int companyActorId,User companyActor)
        {
            
        }
    }
}
