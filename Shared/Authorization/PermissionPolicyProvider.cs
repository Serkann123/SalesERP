using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace SalesERP.Shared.Authorization
{
    public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(
            IOptions<AuthorizationOptions> options)
            : base(options)
        {
        }

        public override Task<AuthorizationPolicy?>
            GetPolicyAsync(string policyName)
        {
            if (!policyName.Contains('.'))
                return base.GetPolicyAsync(policyName);

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(
                    new PermissionRequirement(policyName))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(
                policy);
        }
    }
}