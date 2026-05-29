using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class ShopeController : Controller
    {
        private readonly IClient _client;

        public ShopeController(IClient client)
        {
            _client = client;
        }

        public IActionResult Index()
        {
            return View();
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

            try
            {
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

                try
                {
                    var code = await _client.ShopePOSTAsync(shopeDto);
                    if (code != null)
                        extractedCode = code.ToString();
                }
                catch (ApiException apiEx) when (apiEx.StatusCode == 200)
                {
                    var response = apiEx.Response?.Trim().Trim('"');
                    if (!string.IsNullOrEmpty(response) && Guid.TryParse(response, out _))
                    {
                        extractedCode = response;
                    }
                }

                if (string.IsNullOrEmpty(extractedCode))
                {
                    HttpContext.Session.SetString("Error", "Failed to create shop: no code was returned from the server.");
                    return RedirectToAction("Index");
                }

                TempData["Code"] = extractedCode;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                HttpContext.Session.SetString("Error", $"An error occurred while creating the shop: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateShope(Guid code)
        {
            try
            {
                var shopes = await _client.ShopeAllAsync();
                bool xst = shopes.Any(s => s.Code == code);

                if (xst == false)
                {
                    HttpContext.Session.SetString("Error", "This Code is failed.");
                    return RedirectToAction("Index");
                }

                var shope = shopes.FirstOrDefault(s => s.Code == code);

                var shopeVM = new UpdateShopeVM
                {
                    Id = shope.Id,
                    Name = shope.Name,
                    Longitude = shope.Longitude,
                    Latitude = shope.Latitude,
                    PhoneNumber = shope.PhoneNumber,
                    Email = shope.Email,
                    LinksSocialMedia = shope.LinksSocialMedia,
                    AreaId = shope.AreaId,
                    ShopePhoto = shope.ShopePhoto,
                    LogoUrl = shope.LogoUrl,
                    Code = shope.Code
                };

                ViewBag.Areas = await _client.AreaAllAsync();

                return View(shopeVM);
            }
            catch (Exception ex)
            {
                HttpContext.Session.SetString("Error", $"An error occurred: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateShope(UpdateShopeVM shopeVM)
        {
            ViewBag.Areas = await _client.AreaAllAsync();

            try
            {
                var shopeDto = new UpdateShopeDto
                {
                    Id = shopeVM.Id,
                    Name = shopeVM.Name,
                    Longitude = shopeVM.Longitude,
                    Latitude = shopeVM.Latitude,
                    PhoneNumber = shopeVM.PhoneNumber,
                    Email = shopeVM.Email,
                    LinksSocialMedia = shopeVM.LinksSocialMedia,
                    AreaId = shopeVM.AreaId,
                    Code = shopeVM.Code,
                    LogoUrl = shopeVM.LogoUrl,
                    ShopePhoto = shopeVM.ShopePhoto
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

                await _client.ShopePUTAsync(shopeDto);

                return RedirectToAction("Index");
            }
            catch (ApiException apiEx) when (apiEx.StatusCode == 200)
            {
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                HttpContext.Session.SetString("Error", $"An error occurred while updating the shop: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(Guid code)
        {
            try
            {
                var shopes = await _client.ShopeAllAsync();
                bool xst = shopes.Any(s => s.Code == code);

                if (xst == false)
                {
                    HttpContext.Session.SetString("Error", "This Code is failed.");
                    return RedirectToAction("Index");
                }

                var shope = shopes.FirstOrDefault(s => s.Code == code);
                var packages = await _client.ShopePackageAllAsync();
                bool xst2 = packages.Any(p => p.ShopeId == shope.Id);

                if (xst2 == false)
                {
                    HttpContext.Session.SetString("Error", "This Shope has no packages.");
                    return RedirectToAction("Index");
                }

                var package = packages.FirstOrDefault(p => p.ShopeId == shope.Id);

                return View(package);
            }
            catch (Exception ex)
            {
                HttpContext.Session.SetString("Error", $"An error occurred: {ex.Message}");
                return RedirectToAction("Index");
            }
        }
    }
}
