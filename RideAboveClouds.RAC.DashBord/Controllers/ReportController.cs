using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class ReportController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public ReportController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<IActionResult> Index()
        {
            var reports = await _client.ReportAllAsync();

            var role = _tokenHelper.GetRole();

            if (role == "Administrator")
            {
                var applicationUserId = _tokenHelper.GetUserId();
                if (!string.IsNullOrEmpty(applicationUserId))
                {
                    var userRef = await _client.GetByApplicationUserIdAsync(applicationUserId);
                    if (userRef != null)
                    {
                        var adminDetails = await _client.UserGETAsync(userRef.Id);
                        if (adminDetails != null)
                        {
                            reports = reports.Where(r => r.Reported != null && r.Reported.GovernorateId == adminDetails.GovernorateId).ToList();
                        }
                    }
                }
            }

            return View(reports);
        }
    }
}
