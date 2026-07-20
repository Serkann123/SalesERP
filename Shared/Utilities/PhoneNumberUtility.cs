namespace SalesERP.Shared.Utilities;

public static class PhoneNumberUtility
{
    public static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var digits = new string(
            value.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("90") &&
            digits.Length == 12)
        {
            digits = digits[2..];
        }

        if (digits.StartsWith('0') &&
            digits.Length == 11)
        {
            digits = digits[1..];
        }

        return digits;
    }

    public static bool IsValid(string? value)
    {
        var digits = Normalize(value);

        return digits is { Length: 10 } &&
               digits.StartsWith('5');
    }

    public static string Format(string? value)
    {
        var digits = Normalize(value);

        if (string.IsNullOrWhiteSpace(digits))
            return "Belirtilmedi";

        if (digits.Length != 10)
            return value ?? "Belirtilmedi";

        return $"0 ({digits[..3]}) " +
               $"{digits.Substring(3, 3)} " +
               $"{digits.Substring(6, 2)} " +
               $"{digits.Substring(8, 2)}";
    }
}