namespace RideAboveClouds.RAC.DashBord.Helpers
{
    public static class PhotoHelper
    {
        public static string? ToDataUri(string? photoUrl)
        {
            if (string.IsNullOrWhiteSpace(photoUrl))
                return null;

            var trimmed = photoUrl.Trim();

            if (trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                return trimmed;

            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return trimmed;

            return $"data:image/jpeg;base64,{trimmed}";
        }

        public static string GetInitials(string? firstName, string? lastName, string? fallbackName = null)
        {
            var first = firstName?.Trim();
            var last = lastName?.Trim();

            if (!string.IsNullOrEmpty(first) && !string.IsNullOrEmpty(last))
                return $"{char.ToUpper(first[0])}{char.ToUpper(last[0])}";

            if (!string.IsNullOrEmpty(first))
                return char.ToUpper(first[0]).ToString();

            if (!string.IsNullOrWhiteSpace(fallbackName))
            {
                var parts = fallbackName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                    return $"{char.ToUpper(parts[0][0])}{char.ToUpper(parts[1][0])}";
                if (parts.Length == 1 && parts[0].Length > 0)
                    return char.ToUpper(parts[0][0]).ToString();
            }

            return "?";
        }
    }
}
