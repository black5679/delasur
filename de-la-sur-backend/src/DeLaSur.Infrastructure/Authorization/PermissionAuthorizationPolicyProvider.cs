using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace DeLaSur.Infrastructure.Authorization;

internal sealed class PermissionAuthorizationPolicyProvider : DefaultAuthorizationPolicyProvider
{
    private readonly ConcurrentDictionary<string, AuthorizationPolicy> permissionPolicies = new();

    public PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        : base(options)
    {
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        AuthorizationPolicy? configuredPolicy = await base.GetPolicyAsync(policyName);
        if (configuredPolicy is not null)
        {
            return configuredPolicy;
        }

        return permissionPolicies.GetOrAdd(policyName, permission =>
            new AuthorizationPolicyBuilder()
                .AddRequirements(new PermissionRequirement(permission))
                .Build());
    }
}