namespace CommunitySkillExchange.Api.Models.Dtos;

public class CreateUserSkillRequest
{
    public int SkillId { get; set; }
    public string PreferenceType { get; set; } = "Teach";
    public string? ProficiencyLevel { get; set; }
}
