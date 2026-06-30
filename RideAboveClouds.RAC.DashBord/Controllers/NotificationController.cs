using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "Supervisor", "PaymentPoint", "Company")]
    public class NotificationController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public NotificationController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userIdStr = _tokenHelper.GetUserId();
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Auth");
            }
            
            var user = await _client.GetByApplicationUserIdAsync(userIdStr);

            var notifications = await _client.GetUserNotificationsAsync(user.Id);
            return View(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _client.DeleteNotificationAsync(id);
                return Json(new { success = true });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            var userIdStr = _tokenHelper.GetUserId();
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
            {
                return Json(new { count = 0 });
            }

            try
            {
                var notifications = await _client.GetUserNotificationsAsync(userId);
                return Json(new { count = notifications?.Count ?? 0 });
            }
            catch
            {
                return Json(new { count = 0 });
            }
        }
    }
}
