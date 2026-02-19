using Microsoft.AspNetCore.Authorization;
using RoleBasedAuthorizationDemo.Domain;

namespace RoleBasedAuthorizationDemo.Authorization;

public class AdminHandler : AuthorizationHandler<AssumptionAccessRequirement, Assumption>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AssumptionAccessRequirement requirement, Assumption resource)
    {
        var company = context.User.FindFirst("company")?.Value;
        var role = context.User.FindFirst("role")?.Value;

        if (company == resource.Company && role == "admin")
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
