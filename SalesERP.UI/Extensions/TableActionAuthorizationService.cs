using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace SalesERP.UI.Services.Authorization
{
    public class TableActionAuthorizationService
    {
        private readonly IAuthorizationService _authorizationService;

        private static readonly Dictionary<string, string> ResourceNames = new()
        {
            { "Roles", "Role" },
            { "Users", "User" }
        };

        public TableActionAuthorizationService(
            IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public async Task<bool> CanAsync(
            ClaimsPrincipal user,
            string controller,
            string operation)
        {
            var resource = ResourceNames.TryGetValue(
                controller, out var resourceName)
                ? resourceName
                : controller;

            var policy = $"{resource}.{operation}";

            return (await _authorizationService.AuthorizeAsync(user, policy))
                .Succeeded;
        }

        public async Task<bool> CanShowActionsAsync(
            ClaimsPrincipal user,
            string controller)
        {
            if (controller is "StockMovement" or "OrderDetail")
                return false;

            var canUpdate = await CanAsync(user, controller, "Update");

            if (controller == "Order")
                return canUpdate;

            var canDelete = await CanAsync(user, controller, "Delete");

            return canUpdate || canDelete;
        }
    }
}
