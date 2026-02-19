using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoleBasedAuthorizationDemo.Authorization;
using RoleBasedAuthorizationDemo.Domain;
using RoleBasedAuthorizationDemo.Infrastructure;

namespace RoleBasedAuthorizationDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssumptionController : ControllerBase
{
    AssumptionDbContext _dbContext;
    IAuthorizationService _authorizationService;

    public AssumptionController(AssumptionDbContext dbcontext, IAuthorizationService authorizationService)
    {
        _dbContext = dbcontext;
        _authorizationService = authorizationService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAssumptions()
    {
        var assumptions = await _dbContext.Assumptions.ToListAsync();

        var authorizedAssumptions = new List<Assumption>();
        foreach (var assumption in assumptions)
        {
            var result = await _authorizationService.AuthorizeAsync(User, assumption, "CanAccessAssumption");
            if (result.Succeeded)
            {
                authorizedAssumptions.Add(assumption);
            }
        }
        return Ok(authorizedAssumptions);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAssumption(int id)
    {
        var assumption = await _dbContext.Assumptions.FirstOrDefaultAsync(x => x.Id == id);
        if (assumption == null)
        {
            return NotFound();
        }
        
        var result = await _authorizationService.AuthorizeAsync(User, assumption, "CanAccessAssumption");
        if (!result.Succeeded)
        {
            return Forbid();
        }
        return Ok(assumption);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PostAssumption([FromBody] Assumption assumption)
    {
        assumption.OwnerId = User.FindFirst("sub")?.Value;
        assumption.Department = User.FindFirst("department")?.Value;
        assumption.Company = User.FindFirst("company")?.Value;

        await _dbContext.Assumptions.AddAsync(assumption);
        await _dbContext.SaveChangesAsync();
        return Ok(assumption);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAssumptions(int id)
    {
        var assumption = _dbContext.Assumptions.FirstOrDefault(x => x.Id == id);
        if (assumption == null)
        {
            return NotFound();
        }

        var result = await _authorizationService.AuthorizeAsync(User, assumption, "CanAccessAssumption");
        if (!result.Succeeded)
        {
            return Forbid();
        }

        _dbContext.Assumptions.Remove(assumption);
        await _dbContext.SaveChangesAsync();
        return Ok(assumption);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAssumption(int id, [FromBody] Assumption assumption)
    {
        var currentAssumption = await _dbContext.Assumptions.FirstOrDefaultAsync( x => x.Id == id);
        if (currentAssumption == null)
        {
            return NotFound();
        }

        var result = await _authorizationService.AuthorizeAsync(User, currentAssumption, "CanAccessAssumption");
        if (!result.Succeeded)
        {
            return Forbid();
        }

        currentAssumption.FromDate = assumption.FromDate;
        currentAssumption.ToDate = assumption.ToDate;
        currentAssumption.Description = assumption.Description;
        currentAssumption.MarketPercentage = assumption.MarketPercentage;
        currentAssumption.IsShared = assumption.IsShared;
        await _dbContext.SaveChangesAsync();
        return Ok(currentAssumption);
    }

    [Authorize]
    [HttpGet("test")]
    public async Task<IActionResult> GetTest()
    {
        var result = "you are authorized";
        return Ok(result);
    }
}