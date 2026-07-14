using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class ShopePackageController : Controller
    {
        private readonly IClient _client;

        public ShopePackageController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index(Guid code)
        {
            var shope = await _client.GetShopeByCodeAsync(code);

            if (shope == null)
            {
                HttpContext.Session.SetString("Error", "This Code is failed.");
                return RedirectToAction("Index", "Shope");
            }

            ViewBag.ShopeId = shope.Id;

            var plans = await _client.ShopePackagePlanAllAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> CreateShopePackage(CreateShopePackageDto shopePackage)
        {
            try
            {
                await _client.ShopePackagePOSTAsync(shopePackage);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteShopePackage(int id)
        {
            try
            {
                await _client.ShopePackageDELETEAsync(id);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Ok();

                return RedirectToAction("Index", "Shope");
            }
            catch (Exception)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return StatusCode(500);

                return RedirectToAction("Index", "Shope");
            }
        }
    }
}