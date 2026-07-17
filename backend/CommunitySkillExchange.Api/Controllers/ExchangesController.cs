using CommunitySkillExchange.Api.Models.Dtos;
using CommunitySkillExchange.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunitySkillExchange.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ExchangesController : ControllerBase
{
    private readonly IExchangeService _exchangeService;

    public ExchangesController(IExchangeService exchangeService)
    {
        _exchangeService = exchangeService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateExchange([FromQuery] int userId, [FromBody] CreateExchangeRequest request, CancellationToken cancellationToken)
    {
        if (userId <= 0)
        {
            return BadRequest(new { message = "Valid userId is required" });
        }

        try
        {
            var exchange = await _exchangeService.CreateExchangeAsync(userId, request, cancellationToken);
            return CreatedAtAction(nameof(GetExchangeById), new { id = exchange.Id }, exchange);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetExchanges([FromQuery] int userId, CancellationToken cancellationToken)
    {
        if (userId <= 0)
        {
            return BadRequest(new { message = "Valid userId is required" });
        }

        var exchanges = await _exchangeService.GetExchangesForUserAsync(userId, cancellationToken);
        return Ok(exchanges);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetExchangeById(int id, CancellationToken cancellationToken)
    {
        var exchange = await _exchangeService.GetExchangeByIdAsync(id, cancellationToken);
        if (exchange == null)
        {
            return NotFound(new { message = $"Exchange with id {id} was not found." });
        }

        return Ok(exchange);
    }

    [HttpPatch("{id:int}/accept")]
    public async Task<IActionResult> AcceptExchange(int id, CancellationToken cancellationToken)
    {
        try
        {
            var exchange = await _exchangeService.AcceptExchangeAsync(id, cancellationToken);
            return Ok(exchange);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/decline")]
    public async Task<IActionResult> DeclineExchange(int id, CancellationToken cancellationToken)
    {
        try
        {
            var exchange = await _exchangeService.DeclineExchangeAsync(id, cancellationToken);
            return Ok(exchange);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
