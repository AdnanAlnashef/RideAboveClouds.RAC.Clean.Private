using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ICompanyRepository : IGenericRepository<SponsoringCompany>
    {
    }
}
