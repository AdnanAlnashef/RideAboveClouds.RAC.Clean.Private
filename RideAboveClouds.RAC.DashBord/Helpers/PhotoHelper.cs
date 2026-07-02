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

            var bytes = ParseByteArrayString(trimmed);
            if (bytes != null)
            {
                var base64 = Convert.ToBase64String(bytes);
                var mime = GetMimeType(bytes);
                return $"data:{mime};base64,{base64}";
            }

            try
            {
                var rawBytes = Convert.FromBase64String(trimmed);
                var mime = GetMimeType(rawBytes);
                return $"data:{mime};base64,{trimmed}";
            }
            catch
            {
                return $"data:image/jpeg;base64,{trimmed}";
            }
        }

        private static byte[]? ParseByteArrayString(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return null;

            var cleaned = s.Trim();
            if (cleaned.StartsWith("[") && cleaned.EndsWith("]"))
            {
                cleaned = cleaned.Substring(1, cleaned.Length - 2);
            }

            var parts = cleaned.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return null;

            var bytes = new List<byte>();
            foreach (var part in parts)
            {
                if (byte.TryParse(part, out byte b))
                {
                    bytes.Add(b);
                }
                else
                {
                    return null;
                }
            }

            return bytes.ToArray();
        }

        private static string GetMimeType(byte[] bytes)
        {
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xD8)
                return "image/jpeg";
            if (bytes.Length >= 4 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return "image/png";
            if (bytes.Length >= 3 && bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46)
                return "image/gif";
            if (bytes.Length >= 4 && bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46) // RIFF
                return "image/webp";

            return "image/png"; // default fallback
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
