using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CommunitySkillExchange.Api.Data;
using CommunitySkillExchange.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CommunitySkillExchange.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CommunitySkillExchangeDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(CommunitySkillExchangeDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Email and password are required." });
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var validDemoUsers = new[]
        {
            "aisha@skillswap.dev",
            "daniel@skillswap.dev",
            "mina@skillswap.dev",
            "demo@skillswap.dev",
            "sara@skillswap.dev",
            "omar@skillswap.dev"
        };
        var isValidDemoUser = validDemoUsers.Contains(normalizedEmail) && request.Password == "Pass123$";

        if (!isValidDemoUser)
        {
            return Unauthorized(new { message = "Invalid demo credentials." });
        }

        var user = await _context.Users.FirstOrDefaultAsync(candidate => candidate.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            user = new User
            {
                Name = NormalizeName(normalizedEmail),
                Email = normalizedEmail,
                Bio = "Demo judge account for the Community Skill Exchange application.",
                AvatarUrl = null
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
        }

        var token = CreateToken(user.Email!);
        return Ok(new
        {
            token,
            user = new { id = user.Id, user.Name, user.Email, user.Bio, user.AvatarUrl }
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email");
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new { message = "Your identity token does not contain an email address." });
        }

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);

        if (user is null)
        {
            return NotFound(new { message = "No Community Skill Exchange profile is linked to this login." });
        }

        return Ok(new { id = user.Id, user.Name, user.Email, user.Bio, user.AvatarUrl });
    }

    private string CreateToken(string email)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? "development-jwt-signing-key-please-change";
        var issuer = _configuration["Jwt:Issuer"] ?? "CommunitySkillExchange";
        var audience = _configuration["Jwt:Audience"] ?? "CommunitySkillExchange.Api";
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim(ClaimTypes.Email, email),
            new Claim("name", email)
        };

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string NormalizeName(string email)
    {
        var localPart = email.Split('@')[0];
        return string.Join(" ", localPart.Split('.').Select(part => char.ToUpperInvariant(part[0]) + part[1..]));
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
