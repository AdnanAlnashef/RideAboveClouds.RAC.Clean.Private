using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class SponsoringCompanyController : Controller
    {
        private readonly IClient _client;

        public SponsoringCompanyController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index(string? id = null)
        {
            ICollection<SponsoringCompanyDto> companies = await _client.SponsoringCompanyAllAsync();

            if (!string.IsNullOrWhiteSpace(id))
            {
                try
                {
                    var admin = await _client.GetByApplicationUserIdAsync(id);
                    companies = companies
                        .Where(c => c.CompanyActor != null && c.CompanyActor.GovernorateId == admin.GovernorateId)
                        .ToList();
                }
                catch (Exception)
                {
                    companies = new List<SponsoringCompanyDto>();
                }
            }

            return View(companies);
        }

        [HttpGet]
        public async Task<IActionResult> ChangeIsActive(int companyId, bool isActive)
        {
            await _client.SponsoringCompanyPATCHAsync(companyId, isActive);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCompany(int companyId)
        {
            var company = await _client.SponsoringCompanyGETAsync(companyId);

            var userDto = new UpdateUserDto
            {
                Id = company.CompanyActorId,
                NationalId = company.CompanyActor.NationalId,
                FirstName = company.CompanyActor.FirstName,
                LastName = company.CompanyActor.LastName,
                UserName = company.CompanyActor.UserName,
                Email = company.CompanyActor.Email,
                PhoneNumber = company.CompanyActor.PhoneNumber,
                Password = company.CompanyActor.Password,
                PhotoUrl = company.CompanyActor.PhotoUrl,
                DisplayName = company.CompanyActor.DisplayName,
                ExperianceYears = company.CompanyActor.ExperianceYears,
                GovernorateId = company.CompanyActor.GovernorateId,
            };

            var companyDto = new UpdateSponsoringCompanyDto
            {
                Id = companyId,
                CompanyActorId = company.CompanyActorId,
                CompanyName = company.CompanyName,
                CommercialRegistrationNumber = company.CommercialRegistrationNumber,
                CompanyActor = userDto,
                EmailOfficial = company.EmailOfficial,
                TaxNumber = company.TaxNumber,
                OfficialNumber = company.OfficialNumber,
                Address = company.Address
            };

            return View(companyDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCompany(UpdateSponsoringCompanyDto companyDto, IFormFile? photo)
        {
            if (photo is not null)
            {
                using var memoryStream = new MemoryStream();
                await photo.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                companyDto.CompanyActor.PhotoUrl = Convert.ToBase64String(imageBytes);
            }

            await _client.SponsoringCompanyPUTAsync(companyDto);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await _client.SponsoringCompanyDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var company = await _client.SponsoringCompanyGETAsync(id);
            return View(company);
        }
    }
}
