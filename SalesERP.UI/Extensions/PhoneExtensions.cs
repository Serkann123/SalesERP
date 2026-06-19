namespace SalesERP.UI.Extensions
{
    public static class PhoneExtensions
    {
        public static string FormatForDisplay(this string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return string.Empty;

            var digits = ExtractMobileDigits(phone);
            if (digits is null)
                return phone.Trim();

            return $"({digits[..3]}) {digits[3..6]} {digits[6..8]} {digits[8..10]}";
        }

        public static string ToTelHref(this string? phone)
        {
            var digits = ExtractMobileDigits(phone);
            return digits is null ? string.Empty : $"+90{digits}";
        }

        private static string? ExtractMobileDigits(string phone)
        {
            var digits = new string(phone.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("90") && digits.Length == 12)
                digits = digits[2..];
            else if (digits.StartsWith('0') && digits.Length == 11)
                digits = digits[1..];

            return digits.Length == 10 && digits.StartsWith('5') ? digits : null;
        }
    }
}
