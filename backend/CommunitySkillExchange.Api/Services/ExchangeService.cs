using CommunitySkillExchange.Api.Data;
using CommunitySkillExchange.Api.Models;
using CommunitySkillExchange.Api.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace CommunitySkillExchange.Api.Services;

public class ExchangeService : IExchangeService
{
    private readonly CommunitySkillExchangeDbContext _context;

    public ExchangeService(CommunitySkillExchangeDbContext context)
    {
        _context = context;
    }

    public async Task<ExchangeSessionDto> CreateExchangeAsync(int requesterId, CreateExchangeRequest request, CancellationToken cancellationToken = default)
    {
        var requester = await _context.Users.FindAsync(new object[] { requesterId }, cancellationToken);
        if (requester == null)
        {
            throw new KeyNotFoundException($"Requester with id {requesterId} was not found.");
        }

        var receiver = await _context.Users.FindAsync(new object[] { request.ReceiverId }, cancellationToken);
        if (receiver == null)
        {
            throw new KeyNotFoundException($"Receiver with id {request.ReceiverId} was not found.");
        }

        var requestedSkill = await _context.Skills.FindAsync(new object[] { request.RequestedSkillId }, cancellationToken);
        if (requestedSkill == null)
        {
            throw new KeyNotFoundException($"Requested skill with id {request.RequestedSkillId} was not found.");
        }

        var offeredSkill = await _context.Skills.FindAsync(new object[] { request.OfferedSkillId }, cancellationToken);
        if (offeredSkill == null)
        {
            throw new KeyNotFoundException($"Offered skill with id {request.OfferedSkillId} was not found.");
        }

        var exchangeSession = new ExchangeSession
        {
            RequesterId = requesterId,
            ReceiverId = request.ReceiverId,
            RequestedSkillId = request.RequestedSkillId,
            OfferedSkillId = request.OfferedSkillId,
            Status = "Pending",
            Notes = request.Notes
        };

        _context.ExchangeSessions.Add(exchangeSession);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(exchangeSession, requester, receiver, requestedSkill, offeredSkill);
    }

    public async Task<List<ExchangeSessionDto>> GetExchangesForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var exchanges = await _context.ExchangeSessions
            .Include(es => es.Requester)
            .Include(es => es.Receiver)
            .Include(es => es.RequestedSkill)
            .Include(es => es.OfferedSkill)
            .Where(es => es.RequesterId == userId || es.ReceiverId == userId)
            .ToListAsync(cancellationToken);

        return exchanges.Select(es => MapToDto(es)).ToList();
    }

    public async Task<ExchangeSessionDto?> GetExchangeByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var exchange = await _context.ExchangeSessions
            .Include(es => es.Requester)
            .Include(es => es.Receiver)
            .Include(es => es.RequestedSkill)
            .Include(es => es.OfferedSkill)
            .FirstOrDefaultAsync(es => es.Id == id, cancellationToken);

        return exchange == null ? null : MapToDto(exchange);
    }

    public async Task<ExchangeSessionDto> AcceptExchangeAsync(int id, CancellationToken cancellationToken = default)
    {
        var exchange = await _context.ExchangeSessions
            .Include(es => es.Requester)
            .Include(es => es.Receiver)
            .Include(es => es.RequestedSkill)
            .Include(es => es.OfferedSkill)
            .FirstOrDefaultAsync(es => es.Id == id, cancellationToken);

        if (exchange == null)
        {
            throw new KeyNotFoundException($"Exchange with id {id} was not found.");
        }

        exchange.Status = "Accepted";
        exchange.AcceptedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(exchange);
    }

    public async Task<ExchangeSessionDto> DeclineExchangeAsync(int id, CancellationToken cancellationToken = default)
    {
        var exchange = await _context.ExchangeSessions
            .Include(es => es.Requester)
            .Include(es => es.Receiver)
            .Include(es => es.RequestedSkill)
            .Include(es => es.OfferedSkill)
            .FirstOrDefaultAsync(es => es.Id == id, cancellationToken);

        if (exchange == null)
        {
            throw new KeyNotFoundException($"Exchange with id {id} was not found.");
        }

        exchange.Status = "Declined";
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(exchange);
    }

    private static ExchangeSessionDto MapToDto(ExchangeSession exchange)
    {
        return new ExchangeSessionDto
        {
            Id = exchange.Id,
            RequesterId = exchange.RequesterId,
            RequesterName = exchange.Requester.Name,
            ReceiverId = exchange.ReceiverId,
            ReceiverName = exchange.Receiver.Name,
            RequestedSkillName = exchange.RequestedSkill.Name,
            OfferedSkillName = exchange.OfferedSkill.Name,
            Status = exchange.Status,
            Notes = exchange.Notes,
            RequestedAt = exchange.RequestedAt,
            AcceptedAt = exchange.AcceptedAt
        };
    }

    private static ExchangeSessionDto MapToDto(ExchangeSession exchange, User requester, User receiver, Skill requestedSkill, Skill offeredSkill)
    {
        return new ExchangeSessionDto
        {
            Id = exchange.Id,
            RequesterId = exchange.RequesterId,
            RequesterName = requester.Name,
            ReceiverId = exchange.ReceiverId,
            ReceiverName = receiver.Name,
            RequestedSkillName = requestedSkill.Name,
            OfferedSkillName = offeredSkill.Name,
            Status = exchange.Status,
            Notes = exchange.Notes,
            RequestedAt = exchange.RequestedAt,
            AcceptedAt = exchange.AcceptedAt
        };
    }
}
