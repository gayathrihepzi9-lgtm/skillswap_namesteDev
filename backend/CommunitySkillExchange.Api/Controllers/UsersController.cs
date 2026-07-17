using CommunitySkillExchange.Api.Models.Dtos;
using CommunitySkillExchange.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunitySkillExchange.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var user = await _userService.CreateUserAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, ToDto(user));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUserById(int id, CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound(new { message = $"User with id {id} was not found." });
        }

        return Ok(ToDto(user));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userService.UpdateUserAsync(id, request, cancellationToken);
            return Ok(ToDto(user));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{userId:int}/skills")]
    public async Task<IActionResult> AddSkillToUser(int userId, [FromBody] CreateUserSkillRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var userSkill = await _userService.AddSkillToUserAsync(userId, request, cancellationToken);
            return CreatedAtAction(nameof(GetUserById), new { id = userId }, new
            {
                userSkill.Id,
                userSkill.UserId,
                userSkill.SkillId,
                userSkill.PreferenceType,
                userSkill.ProficiencyLevel
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{userId:int}/skills/{skillId:int}")]
    public async Task<IActionResult> RemoveSkillFromUser(int userId, int skillId, CancellationToken cancellationToken)
    {
        var removed = await _userService.RemoveSkillFromUserAsync(userId, skillId, cancellationToken);
        if (!removed)
        {
            return NotFound(new { message = $"Skill association for user {userId} and skill {skillId} was not found." });
        }

        return NoContent();
    }

    private static UserDto ToDto(Models.User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Bio = user.Bio,
            Email = user.Email,
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt,
            Skills = user.UserSkills.Select(userSkill => new UserSkillDto
            {
                Id = userSkill.Id,
                SkillId = userSkill.SkillId,
                Name = userSkill.Skill?.Name ?? string.Empty,
                Category = userSkill.Skill?.Category ?? string.Empty,
                PreferenceType = userSkill.PreferenceType,
                ProficiencyLevel = userSkill.ProficiencyLevel
            }).ToList()
        };
    }
}
