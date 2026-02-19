using Microsoft.AspNetCore.Authorization;
using RoleBasedAuthorizationDemo.Domain;

namespace RoleBasedAuthorizationDemo.Authorization;

public class OwnerHandler : AuthorizationHandler<AssumptionAccessRequirement, Assumption>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AssumptionAccessRequirement requirement, Assumption resource)
    {
        var userId = context.User.FindFirst("sub")?.Value;

        if (userId == resource.OwnerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
