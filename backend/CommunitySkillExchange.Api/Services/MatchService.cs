using CommunitySkillExchange.Api.Data;
using CommunitySkillExchange.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CommunitySkillExchange.Api.Services;

public class MatchService : IMatchService
{
    private readonly CommunitySkillExchangeDbContext _context;

    public MatchService(CommunitySkillExchangeDbContext context)
    {
        _context = context;
    }

    public async Task<List<MatchResultDto>> GetMatchesForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        // Get the current user
        var currentUser = await _context.Users
            .Include(u => u.UserSkills)
            .ThenInclude(us => us.Skill)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (currentUser == null)
        {
            return new List<MatchResultDto>();
        }

        // Get all users except the current one
        var allUsers = await _context.Users
            .Include(u => u.UserSkills)
            .ThenInclude(us => us.Skill)
            .Where(u => u.Id != userId)
            .ToListAsync(cancellationToken);

        var matches = new List<MatchResultDto>();

        // Calculate match score for each user
        foreach (var user in allUsers)
        {
            var userTeachSkills = user.UserSkills
                .Where(us => us.PreferenceType == "Teach")
                .Select(us => us.Skill.Name)
                .ToList();

            var userLearnSkills = user.UserSkills
                .Where(us => us.PreferenceType == "Learn")
                .Select(us => us.Skill.Name)
                .ToList();

            var currentUserLearnSkills = currentUser.UserSkills
                .Where(us => us.PreferenceType == "Learn")
                .Select(us => us.Skill.Name)
                .ToList();

            var currentUserTeachSkills = currentUser.UserSkills
                .Where(us => us.PreferenceType == "Teach")
                .Select(us => us.Skill.Name)
                .ToList();

            // Match score = skills the other user can teach that we want to learn
            var sharedTeachSkills = userTeachSkills.Intersect(currentUserLearnSkills).ToList();
            var sharedLearnSkills = userLearnSkills.Intersect(currentUserTeachSkills).ToList();

            var matchScore = sharedTeachSkills.Count * 10 + sharedLearnSkills.Count * 5;

            // Only include users with at least one shared skill
            if (matchScore > 0)
            {
                matches.Add(new MatchResultDto
                {
                    UserId = user.Id,
                    Name = user.Name,
                    Bio = user.Bio,
                    MatchScore = matchScore,
                    TeachSkills = userTeachSkills,
                    LearnSkills = userLearnSkills
                });
            }
        }

        // Sort by match score descending
        return matches.OrderByDescending(m => m.MatchScore).ToList();
    }

    public async Task<List<MatchResultDto>> SearchUsersBySkillAsync(int skillId, string preferenceType, int? excludeUserId, CancellationToken cancellationToken = default)
    {
        var users = await _context.Users
            .Include(user => user.UserSkills)
            .ThenInclude(userSkill => userSkill.Skill)
            .Where(user => (!excludeUserId.HasValue || user.Id != excludeUserId.Value)
                && user.UserSkills.Any(userSkill => userSkill.SkillId == skillId && userSkill.PreferenceType == preferenceType))
            .ToListAsync(cancellationToken);

        return users.Select(user => new MatchResultDto
        {
            UserId = user.Id,
            Name = user.Name,
            Bio = user.Bio,
            MatchScore = 0,
            TeachSkills = user.UserSkills
                .Where(userSkill => userSkill.PreferenceType == "Teach")
                .Select(userSkill => userSkill.Skill.Name)
                .ToList(),
            LearnSkills = user.UserSkills
                .Where(userSkill => userSkill.PreferenceType == "Learn")
                .Select(userSkill => userSkill.Skill.Name)
                .ToList()
        }).OrderBy(user => user.Name).ToList();
    }
}
