namespace CommunitySkillExchange.Api.Models.Dtos;

public class CreateUserRequest
{
    public string Name { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}
