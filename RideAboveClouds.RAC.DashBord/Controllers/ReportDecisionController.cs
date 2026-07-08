using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class ReportDecisionController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public ReportDecisionController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int reportId)
        {
            var applicationUserId = _tokenHelper.GetUserId();
            var userRef = await _client.GetByApplicationUserIdAsync(applicationUserId);
            var adminId = userRef != null ? userRef.Id : 0;

            var dto = new CreateReportingDecisionDto
            {
                ReportId = reportId,
                AdminId = adminId
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReportingDecisionDto dto)
        {
            if (ModelState.IsValid)
            {
                await _client.ReportingDecisionPOSTAsync(dto);
                return RedirectToAction("Index", "Report");
            }
            return View(dto);
        }
    }
}
