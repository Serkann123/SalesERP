using SalesERP.Entity.Enum;

namespace SalesERP.UI.Extensions
{
    public static class CustomerDisplayExtensions
    {
        public static string GetSectorIconClass(this CustomerTypeEnum type) => type switch
        {
            CustomerTypeEnum.Grocery => "type-grocery",
            CustomerTypeEnum.Stationery => "type-stationery",
            CustomerTypeEnum.LiquorStore => "type-liquor",
            CustomerTypeEnum.CafeRestaurant => "type-cafe",
            _ => "type-other"
        };

        public static string GetSectorIcon(
           this CustomerTypeEnum type)
        {
            return type switch
            {
                CustomerTypeEnum.Grocery =>"bi-cart3",
                CustomerTypeEnum.Stationery => "bi-pencil",
                CustomerTypeEnum.LiquorStore =>"bi-cup-straw",
                CustomerTypeEnum.CafeRestaurant =>"bi-cup-hot",

                _ => "bi-shop"
            };
        }

        public static string ToGoogleMapsUrl(this string? address, string? district, string? city)
        {
            var parts = new[] { address, district, city, "Türkiye" }
                .Where(part => !string.IsNullOrWhiteSpace(part));

            var query = string.Join(", ", parts);
            if (string.IsNullOrWhiteSpace(query))
                return string.Empty;

            return $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(query)}";
        }
    }
}
