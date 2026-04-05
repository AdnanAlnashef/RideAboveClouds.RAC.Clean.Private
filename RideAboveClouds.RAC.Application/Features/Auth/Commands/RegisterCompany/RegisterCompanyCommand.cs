using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCompany
{
    public class RegisterCompanyCommand : IRequest<Unit>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string NationalId { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public int GovernorateId { get; set; }
        public string CompanyName { get; set; }
        public string OfficialEmail { get; set; }
        public string OfficialNumber { get; set; }
        public string Address { get; set; }
        public string TaxNumber { get; set; }
        public string CommercialRegistrationNumber { get; set; }
        public int ExperianceYears { get; set; }
    }
}
