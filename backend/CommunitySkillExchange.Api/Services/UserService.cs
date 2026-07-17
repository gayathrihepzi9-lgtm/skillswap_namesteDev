using CommunitySkillExchange.Api.Data;
using CommunitySkillExchange.Api.Models;
using CommunitySkillExchange.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CommunitySkillExchange.Api.Services;

public class UserService : IUserService
{
    private readonly CommunitySkillExchangeDbContext _context;

    public UserService(CommunitySkillExchangeDbContext context)
    {
        _context = context;
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = new User
        {
            Name = request.Name,
            Bio = request.Bio,
            Email = request.Email,
            AvatarUrl = request.AvatarUrl
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.UserSkills)
            .ThenInclude(us => us.Skill)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User> UpdateUserAsync(int id, CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
        if (user is null)
        {
            throw new KeyNotFoundException($"User with id {id} was not found.");
        }

        user.Name = request.Name;
        user.Bio = request.Bio;
        user.Email = request.Email;
        user.AvatarUrl = request.AvatarUrl;

        await _context.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<UserSkill> AddSkillToUserAsync(int userId, CreateUserSkillRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user is null)
        {
            throw new KeyNotFoundException($"User with id {userId} was not found.");
        }

        var skill = await _context.Skills.FindAsync(new object[] { request.SkillId }, cancellationToken);
        if (skill is null)
        {
            throw new KeyNotFoundException($"Skill with id {request.SkillId} was not found.");
        }

        var userSkill = new UserSkill
        {
            UserId = userId,
            SkillId = request.SkillId,
            PreferenceType = request.PreferenceType,
            ProficiencyLevel = request.ProficiencyLevel
        };

        _context.UserSkills.Add(userSkill);
        await _context.SaveChangesAsync(cancellationToken);
        return userSkill;
    }

    public async Task<bool> RemoveSkillFromUserAsync(int userId, int skillId, CancellationToken cancellationToken = default)
    {
        var userSkill = await _context.UserSkills
            .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillId == skillId, cancellationToken);

        if (userSkill is null)
        {
            return false;
        }

        _context.UserSkills.Remove(userSkill);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
