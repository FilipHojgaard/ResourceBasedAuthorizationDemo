using Microsoft.EntityFrameworkCore;
using RoleBasedAuthorizationDemo.Domain;

namespace RoleBasedAuthorizationDemo.Infrastructure;

public class AssumptionDbContext : DbContext
{
    public AssumptionDbContext(DbContextOptions<AssumptionDbContext> options) : base(options)
    {
    }

    public DbSet<Assumption> Assumptions { get; set; }
}
