using Microsoft.AspNetCore.Authorization;
using RoleBasedAuthorizationDemo.Domain;

namespace RoleBasedAuthorizationDemo.Authorization;

public class DepartmentHandler : AuthorizationHandler<AssumptionAccessRequirement, Assumption>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AssumptionAccessRequirement requirement, Assumption resource)
    {
        var department = context.User.FindFirst("department")?.Value;
        var company = context.User.FindFirst("company")?.Value;

        if (company == resource.Company && department == resource.Department && resource.IsShared)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
