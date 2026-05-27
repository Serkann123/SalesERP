using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.WebHelpers
{
    public static class HashidsRouteHelper
    {
        public static void SetHashedRouteId(
            IDictionary<string, string> routeValues,
            IHashProvider hashService,
            int id)
        {
            if (id <= 0)
                return;

            // ID'yi hash'le, Orijinal AnchorTagHelper'ın route sözlüğüne "id" olarak ekle
            routeValues["id"] = hashService.Encode(id);
        }
    }
}
