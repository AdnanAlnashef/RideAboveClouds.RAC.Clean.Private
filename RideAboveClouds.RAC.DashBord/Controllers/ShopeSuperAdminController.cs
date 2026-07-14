using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin")]
    public class ShopeSuperAdminController : Controller
    {
        private readonly IClient _client;

        public ShopeSuperAdminController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var shopes = await _client.ShopeAllAsync();
            return View(shopes);
        }

        [HttpGet]
        public async Task<IActionResult> CreateShope()
        {
            ViewBag.Areas = await _client.AreaAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateShope(CreateShopeVM shopeVM)
        {
            ViewBag.Areas = await _client.AreaAllAsync();

            var shopeDto = new CreateShopeDto
            {
                Name = shopeVM.Name,
                Longitude = shopeVM.Longitude,
                Latitude = shopeVM.Latitude,
                PhoneNumber = shopeVM.PhoneNumber,
                Email = shopeVM.Email,
                LinksSocialMedia = shopeVM.LinksSocialMedia,
                AreaId = shopeVM.AreaId
            };

            if (shopeVM.LogoFile is not null)
            {
                using var memoryStream = new MemoryStream();
                await shopeVM.LogoFile.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                shopeDto.LogoUrl = Convert.ToBase64String(imageBytes);
            }

            if (shopeVM.ShopePhotoFile is not null)
            {
                using var memoryStream = new MemoryStream();
                await shopeVM.ShopePhotoFile.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                shopeDto.ShopePhoto = Convert.ToBase64String(imageBytes);
            }

            string? extractedCode = null;


            var code = await _client.ShopePOSTAsync(shopeDto);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var shope = await _client.ShopeGETAsync(id);

            return View(shope);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteShope(int id)
        {
            await _client.ShopeDELETEAsync(id);
            return RedirectToAction("Index");
        }
    }
}
