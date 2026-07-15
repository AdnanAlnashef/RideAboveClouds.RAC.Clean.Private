using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class PaymentPointController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public PaymentPointController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<IActionResult> Index(string? id = null)
        {
            ICollection<PaymentPointDto> points;
            if (id is not null)
            {
                var admin = await _client.GetByApplicationUserIdAsync(id);
                points = await _client.GetAllByGovernorateAsync(admin.GovernorateId);
            }
            else
                points = await _client.PaymentPointAllAsync();
            return View(points);
        }

        public async Task<IActionResult> AddPaymentPoint()
        {
            var governorates = await _client.GovernorateAllAsync();
            var model = new CreatePaymentPointVM();
            var role = _tokenHelper.GetRole();

            // A regional Administrator is scoped to their own governorate, so the
            // governorate selector must only offer theirs (and be pre-selected).
            // SuperAdmin remains global and may choose any governorate.
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                governorates = governorates.Where(g => g.Id == adminUser.GovernorateId).ToList();
                model.GovernorateId = adminUser.GovernorateId;
                ViewBag.IsGovernorateLocked = true;
            }
            else
            {
                ViewBag.IsGovernorateLocked = false;
            }

            ViewBag.Governorates = governorates;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddPaymentPoint(CreatePaymentPointVM paymentPoint)
        {
            var role = _tokenHelper.GetRole();
            var governorates = await _client.GovernorateAllAsync();

            // Defense-in-depth: a regional Administrator can only create points in
            // their own governorate. Ignore any GovernorateId submitted by the
            // client and force it to the admin's governorate.
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                paymentPoint.GovernorateId = adminUser.GovernorateId;
                governorates = governorates.Where(g => g.Id == adminUser.GovernorateId).ToList();
                ViewBag.IsGovernorateLocked = true;
            }
            else
            {
                ViewBag.IsGovernorateLocked = false;
            }

            ViewBag.Governorates = governorates;
            var paymentPointDto = new CreatePaymentPointDto
            {
                FirstName = paymentPoint.FirstName,
                LastName = paymentPoint.LastName,
                DisplayName = paymentPoint.DisplayName,
                UserName = paymentPoint.UserName,
                Email = paymentPoint.Email,
                Password = paymentPoint.Password,
                Address = paymentPoint.Address,
                ChashPointName = paymentPoint.ChashPointName,
                PhoneNumber = paymentPoint.PhoneNumber,
                TotalCommissionEarned = paymentPoint.TotalCommissionEarned,
                CommissionRate = paymentPoint.CommissionRate,
                WalletBalance = paymentPoint.WalletBalance,
                ExperianceYears = paymentPoint.ExperianceYears,
                GovernorateId = paymentPoint.GovernorateId,
                Longitude = paymentPoint.Longitude,
                Latitude = paymentPoint.Latitude,
                IsActivePoint = paymentPoint.IsActivePoint,
                NationalId = paymentPoint.NationalId
            };
            if (paymentPoint.PhotoUrl is not null)
            {
                using var memoryStream = new MemoryStream();
                await paymentPoint.PhotoUrl.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                paymentPointDto.PhotoUrl = Convert.ToBase64String(imageBytes);
            }
            await _client.PaymentPointPOSTAsync(paymentPointDto);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditPaymentPoint(int id)
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();

            var paymentPoint = await _client.GetPaymentPointByIdAsync(id);
            var paymentPointDto = new UpdatePaymentPointVM
            {
                Id = paymentPoint.Id,
                ApplicationUserId = paymentPoint.User.ApplicationUserId,
                FirstName = paymentPoint.User.FirstName,
                LastName = paymentPoint.User.LastName,
                Email = paymentPoint.User.Email,
                Password = paymentPoint.User.Password,
                ExperianceYears = paymentPoint.User.ExperianceYears,
                PhoneNumber = paymentPoint.User.PhoneNumber,
                NationalId = paymentPoint.User.NationalId,
                UserId = paymentPoint.UserId,
                ChashPointName = paymentPoint.ChashPointName,
                Address = paymentPoint.Address,
                PhotoUrl = paymentPoint.User.PhotoUrl,
                Banned = paymentPoint.User.Banned,
                IsActive = paymentPoint.User.IsActive,
                IsActivePoint = paymentPoint.IsActivePoint,
                WalletBalance = paymentPoint.WalletBalance,
                TotalCommissionEarned = paymentPoint.TotalCommissionEarned,
                CommissionRate = paymentPoint.CommissionRate,
                Longitude = paymentPoint.Longitude,
                Latitude = paymentPoint.Latitude,
                DisplayName = paymentPoint.User.DisplayName,
                UserName = paymentPoint.User.UserName
            };

            return View(paymentPointDto);
        }

        [HttpPost]
        public async Task<IActionResult> EditPaymentPoint(UpdatePaymentPointVM paymentPoint)
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            var paymentPointDto = new UpdatePaymentPointDto
            {
                FirstName = paymentPoint.FirstName,
                LastName = paymentPoint.LastName,
                DisplayName = paymentPoint.DisplayName,
                UserName = paymentPoint.UserName,
                Email = paymentPoint.Email,
                Password = paymentPoint.Password,
                Address = paymentPoint.Address,
                ChashPointName = paymentPoint.ChashPointName,
                PhoneNumber = paymentPoint.PhoneNumber,
                TotalCommissionEarned = paymentPoint.TotalCommissionEarned,
                CommissionRate = paymentPoint.CommissionRate,
                WalletBalance = paymentPoint.WalletBalance,
                ExperianceYears = paymentPoint.ExperianceYears,
                GovernorateId = paymentPoint.GovernorateId,
                Longitude = paymentPoint.Longitude,
                Latitude = paymentPoint.Latitude,
                IsActivePoint = paymentPoint.IsActivePoint,
                NationalId = paymentPoint.NationalId,
                Id = paymentPoint.Id,
                ApplicationUserId = paymentPoint.ApplicationUserId,
                UserId = paymentPoint.UserId,
                Banned = paymentPoint.Banned,
                IsActive = paymentPoint.IsActive
            };
            if (paymentPoint.PhotoFile is not null)
            {
                using var memoryStream = new MemoryStream();
                await paymentPoint.PhotoFile.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                paymentPointDto.PhotoUrl = Convert.ToBase64String(imageBytes);
            }
            await _client.PaymentPointPUTAsync(paymentPointDto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeletePaymentPoint(int id)
        {
            await _client.PaymentPointDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var point = await _client.GetPaymentPointByIdAsync(id);
            return View(point);
        }

        [HttpGet]
        public async Task<IActionResult> ToggleActive(int id, bool isActive)
        {
            await _client.ChangePointIsActiveStatusAsync(id, isActive);
            return RedirectToAction("Index");
        }
    }
}
