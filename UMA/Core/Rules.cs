using System.Text.RegularExpressions;

namespace UMA.Core;

// Small checks shared by the Catalog and Users pages (same rules as the website)
public static class Rules
{
    public static string? PersonName(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value)) return $"{label} is required.";
        if (value.Length < 2) return $"{label} must be at least 2 characters.";
        if (value.Length > 100) return $"{label} must be at most 100 characters.";
        if (!Regex.IsMatch(value, @"^\p{L}[\p{L}\p{M}.' \-]*$")) return $"{label} can only contain letters, spaces and . ' -";
        return null;
    }

    // Accepts 09123456789, 0912-345-6789 or +63 912 345 6789. Gives back 0912-345-6789.
    public static string? Phone(string value, string label, out string formatted)
    {
        formatted = "";
        if (string.IsNullOrWhiteSpace(value)) return $"{label} is required.";
        var digits = new string(value.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("63") && digits.Length == 12) digits = "0" + digits[2..];

        if (!Regex.IsMatch(value, @"^[0-9+()\- ]+$") || digits.Length != 11 || !digits.StartsWith("09"))
            return $"{label} must be an 11-digit number starting with 09, e.g. 09123456789.";

        formatted = $"{digits[..4]}-{digits[4..7]}-{digits[7..]}";
        return null;
    }
}