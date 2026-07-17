using CommunitySkillExchange.Api.Models.Dtos;

namespace CommunitySkillExchange.Api.Services;

public interface IMatchService
{
    Task<List<MatchResultDto>> GetMatchesForUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<List<MatchResultDto>> SearchUsersBySkillAsync(int skillId, string preferenceType, int? excludeUserId, CancellationToken cancellationToken = default);
}
