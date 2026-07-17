namespace CommunitySkillExchange.Api.Models.Dtos;

public class MatchResultDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public int MatchScore { get; set; }
    public List<string> TeachSkills { get; set; } = new();
    public List<string> LearnSkills { get; set; } = new();
}
