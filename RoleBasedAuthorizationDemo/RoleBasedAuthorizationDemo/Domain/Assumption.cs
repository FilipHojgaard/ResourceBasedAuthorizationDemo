namespace RoleBasedAuthorizationDemo.Domain;

public class Assumption
{
    public int Id { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int? MarketPercentage { get; set; }
    public string? Description { get; set; }

    // Authorization

    public string? OwnerId { get; set; } // maps to 'sub' claim
    public string? Department { get; set; } // owners department at time of creation
    public string? Company { get; set; } // owners company at time of creation
    public bool IsShared { get; set; } // enables department-level access
}
