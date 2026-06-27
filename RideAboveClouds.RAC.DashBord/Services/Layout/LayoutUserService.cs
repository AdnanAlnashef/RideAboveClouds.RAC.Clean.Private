using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Services.Layout
{
    public class LayoutUserService : ILayoutUserService
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;
        private LayoutUserViewModel? _cached;

        public LayoutUserService(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<LayoutUserViewModel> GetCurrentUserAsync()
        {
            if (_cached != null)
                return _cached;

            var role = _tokenHelper.GetRole();
            var appUserId = _tokenHelper.GetUserId();

            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(appUserId))
            {
                _cached = LayoutUserViewModel.Guest();
                return _cached;
            }

            if (role == "SuperAdmin")
            {
                _cached = new LayoutUserViewModel
                {
                    DisplayName = "Super Admin",
                    DisplayNameI18nKey = "layout_user_super_admin",
                    RoleI18nKey = "layout_role_super_admin",
                    Initials = "SA",
                    IsSuperAdmin = true,
                    UseDefaultAvatar = true,
                    CanViewProfile = false,
                    ApplicationUserId = appUserId,
                    Role = role
                };
                return _cached;
            }

            try
            {
                var userRef = await _client.GetByApplicationUserIdAsync(appUserId);

                _cached = role switch
                {
                    "PaymentPoint" => await BuildPaymentPointUserAsync(userRef.Id, appUserId, role),
                    "Company" => await BuildCompanyUserAsync(userRef.Id, appUserId, role),
                    _ => BuildStandardUser(await _client.UserGETAsync(userRef.Id), appUserId, role)
                };
            }
            catch
            {
                _cached = LayoutUserViewModel.Fallback(role);
                _cached.ApplicationUserId = appUserId;
            }

            return _cached;
        }

        private async Task<LayoutUserViewModel> BuildPaymentPointUserAsync(int userId, string appUserId, string role)
        {
            var point = await _client.GetPaymentPointByUserIdAsync(userId);
            var user = point.User;
            var displayName = !string.IsNullOrWhiteSpace(point.ChashPointName)
                ? point.ChashPointName
                : ResolveDisplayName(user);

            return new LayoutUserViewModel
            {
                DisplayName = displayName,
                RoleI18nKey = LayoutUserViewModel.MapRoleI18nKey(role),
                Initials = PhotoHelper.GetInitials(user?.FirstName, user?.LastName, displayName),
                PhotoSrc = PhotoHelper.ToDataUri(user?.PhotoUrl),
                UseDefaultAvatar = string.IsNullOrEmpty(user?.PhotoUrl),
                CanViewProfile = true,
                ApplicationUserId = appUserId,
                Role = role
            };
        }

        private async Task<LayoutUserViewModel> BuildCompanyUserAsync(int userId, string appUserId, string role)
        {
            var company = await _client.GetCompanyByUserIdAsync(userId);
            var actor = company.CompanyActor;

            return new LayoutUserViewModel
            {
                DisplayName = company.CompanyName ?? "Company",
                RoleI18nKey = LayoutUserViewModel.MapRoleI18nKey(role),
                Initials = PhotoHelper.GetInitials(actor?.FirstName, actor?.LastName, company.CompanyName),
                PhotoSrc = PhotoHelper.ToDataUri(actor?.PhotoUrl),
                UseDefaultAvatar = string.IsNullOrEmpty(actor?.PhotoUrl),
                CanViewProfile = true,
                ApplicationUserId = appUserId,
                Role = role
            };
        }

        private static LayoutUserViewModel BuildStandardUser(UserDto user, string appUserId, string role)
        {
            var displayName = ResolveDisplayName(user);

            return new LayoutUserViewModel
            {
                DisplayName = displayName,
                RoleI18nKey = LayoutUserViewModel.MapRoleI18nKey(role),
                Initials = PhotoHelper.GetInitials(user.FirstName, user.LastName, displayName),
                PhotoSrc = PhotoHelper.ToDataUri(user.PhotoUrl),
                UseDefaultAvatar = string.IsNullOrEmpty(user.PhotoUrl),
                CanViewProfile = true,
                ApplicationUserId = appUserId,
                Role = role
            };
        }

        private static string ResolveDisplayName(UserDto? user)
        {
            if (user == null)
                return "User";

            if (!string.IsNullOrWhiteSpace(user.DisplayName))
                return user.DisplayName.Trim();

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            if (!string.IsNullOrWhiteSpace(fullName))
                return fullName;

            if (!string.IsNullOrWhiteSpace(user.UserName))
                return user.UserName;

            return user.Email ?? "User";
        }
    }
}
