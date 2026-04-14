using System.Globalization;

namespace desktop_pos.Helpers;

public static class CurrencyFormatter
{
    private static readonly CultureInfo NumberCulture = new("en-LK");

    public static string Format(decimal amount)
    {
        return $"Rs. {amount.ToString("N2", NumberCulture)}";
    }

    public static bool TryParse(string? text, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = text.Replace("Rs.", "", StringComparison.OrdinalIgnoreCase)
                             .Replace("LKR", "", StringComparison.OrdinalIgnoreCase)
                             .Trim();

        return decimal.TryParse(normalized, NumberStyles.Number, NumberCulture, out value)
            || decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}
