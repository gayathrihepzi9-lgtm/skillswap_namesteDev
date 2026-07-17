namespace CommunitySkillExchange.Api.Models.Dtos;

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<UserSkillDto> Skills { get; set; } = new();
}

public class UserSkillDto
{
    public int Id { get; set; }
    public int SkillId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string PreferenceType { get; set; } = string.Empty;
    public string? ProficiencyLevel { get; set; }
}
