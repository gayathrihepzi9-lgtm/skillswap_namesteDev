using CommunitySkillExchange.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommunitySkillExchange.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly CommunitySkillExchangeDbContext _context;

    public SkillsController(CommunitySkillExchangeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetSkills(CancellationToken cancellationToken)
    {
        var skills = await _context.Skills
            .OrderBy(skill => skill.Name)
            .Select(skill => new { skill.Id, skill.Name, skill.Category })
            .ToListAsync(cancellationToken);

        return Ok(skills);
    }
}
