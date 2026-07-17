using CommunitySkillExchange.Api.Models;
using CommunitySkillExchange.Api.Models.Dtos;

namespace CommunitySkillExchange.Api.Services;

public interface IExchangeService
{
    Task<ExchangeSessionDto> CreateExchangeAsync(int requesterId, CreateExchangeRequest request, CancellationToken cancellationToken = default);
    Task<List<ExchangeSessionDto>> GetExchangesForUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<ExchangeSessionDto?> GetExchangeByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ExchangeSessionDto> AcceptExchangeAsync(int id, CancellationToken cancellationToken = default);
    Task<ExchangeSessionDto> DeclineExchangeAsync(int id, CancellationToken cancellationToken = default);
}
