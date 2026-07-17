using CommunitySkillExchange.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunitySkillExchange.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly IMatchService _matchService;

    public MatchesController(IMatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMatches([FromQuery] int userId, CancellationToken cancellationToken)
    {
        if (userId <= 0)
        {
            return BadRequest(new { message = "Valid userId is required" });
        }

        var matches = await _matchService.GetMatchesForUserAsync(userId, cancellationToken);
        return Ok(matches);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchBySkill(
        [FromQuery] int skillId,
        [FromQuery] string preferenceType,
        [FromQuery] int? excludeUserId,
        CancellationToken cancellationToken)
    {
        if (skillId <= 0)
        {
            return BadRequest(new { message = "A valid skillId is required" });
        }

        if (preferenceType is not ("Teach" or "Learn"))
        {
            return BadRequest(new { message = "preferenceType must be Teach or Learn" });
        }

        var users = await _matchService.SearchUsersBySkillAsync(skillId, preferenceType, excludeUserId, cancellationToken);
        return Ok(users);
    }
}
