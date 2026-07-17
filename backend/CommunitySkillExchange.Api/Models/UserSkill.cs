namespace CommunitySkillExchange.Api.Models;

public class UserSkill
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SkillId { get; set; }
    public string PreferenceType { get; set; } = "Teach";
    public string? ProficiencyLevel { get; set; }

    public User User { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
