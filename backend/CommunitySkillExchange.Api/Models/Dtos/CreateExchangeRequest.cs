namespace CommunitySkillExchange.Api.Models.Dtos;

public class CreateExchangeRequest
{
    public int ReceiverId { get; set; }
    public int RequestedSkillId { get; set; }
    public int OfferedSkillId { get; set; }
    public string? Notes { get; set; }
}
