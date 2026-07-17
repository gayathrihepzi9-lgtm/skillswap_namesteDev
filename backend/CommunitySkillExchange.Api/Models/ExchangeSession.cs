namespace CommunitySkillExchange.Api.Models;

public class ExchangeSession
{
    public int Id { get; set; }
    public int RequesterId { get; set; }
    public int ReceiverId { get; set; }
    public int RequestedSkillId { get; set; }
    public int OfferedSkillId { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Notes { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }

    public User Requester { get; set; } = null!;
    public User Receiver { get; set; } = null!;
    public Skill RequestedSkill { get; set; } = null!;
    public Skill OfferedSkill { get; set; } = null!;
}
