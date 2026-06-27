namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public class LayoutUserViewModel
    {
        public string DisplayName { get; set; } = "Guest";
        public string? DisplayNameI18nKey { get; set; }
        public string RoleI18nKey { get; set; } = "layout_role_guest";
        public string Initials { get; set; } = "?";
        public string? PhotoSrc { get; set; }
        public bool UseDefaultAvatar { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool CanViewProfile { get; set; }
        public string ApplicationUserId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public static LayoutUserViewModel Guest() => new()
        {
            DisplayName = "Guest",
            DisplayNameI18nKey = "layout_user_guest",
            RoleI18nKey = "layout_role_guest",
            Initials = "?",
            UseDefaultAvatar = true
        };

        public static LayoutUserViewModel Fallback(string role) => new()
        {
            DisplayName = role,
            RoleI18nKey = MapRoleI18nKey(role),
            Initials = role.Length >= 2 ? role[..2].ToUpperInvariant() : "?",
            Role = role,
            UseDefaultAvatar = true,
            CanViewProfile = role != "SuperAdmin"
        };

        public static string MapRoleI18nKey(string role) => role switch
        {
            "SuperAdmin" => "layout_role_super_admin",
            "Administrator" => "profile_admin_role",
            "Supervisor" => "profile_supervisor_role",
            "PaymentPoint" => "profile_payment_point_role",
            "Company" => "profile_sponsoring_company_role",
            _ => "layout_role_guest"
        };
    }
}
