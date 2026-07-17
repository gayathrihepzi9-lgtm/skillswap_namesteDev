using CommunitySkillExchange.Api.Models;
using CommunitySkillExchange.Api.Models.Dtos;

namespace CommunitySkillExchange.Api.Services;

public interface IUserService
{
    Task<User> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<User> UpdateUserAsync(int id, CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserSkill> AddSkillToUserAsync(int userId, CreateUserSkillRequest request, CancellationToken cancellationToken = default);
    Task<bool> RemoveSkillFromUserAsync(int userId, int skillId, CancellationToken cancellationToken = default);
}
