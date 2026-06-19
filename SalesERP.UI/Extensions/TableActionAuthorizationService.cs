using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace SalesERP.UI.Services.Authorization
{
    public class TableActionAuthorizationService
    {
        private readonly IAuthorizationService _authorizationService;

        private static readonly Dictionary<string, string> SpecialPolicies = new()
        {
            { "Users", "SuperAdminOnly" },
            { "Roles", "SuperAdminOnly" }
        };

        public TableActionAuthorizationService(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public async Task<bool> CanShowActionsAsync(ClaimsPrincipal user, string controller)
        {
            var updatePolicy = SpecialPolicies.TryGetValue(controller, out var specialPolicy)
                ? specialPolicy
                : $"{controller}.Update";

            var canUpdate = (await _authorizationService.AuthorizeAsync(user, updatePolicy)).Succeeded;
            var canDelete = (await _authorizationService.AuthorizeAsync(user, "OnlyAdmin")).Succeeded;

            return canUpdate || canDelete;
        }
    }
}