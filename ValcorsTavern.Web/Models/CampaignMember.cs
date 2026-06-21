namespace ValcorsTavern.Web.Models;

public class CampaignMember
{
    public int Id { get; set; }

    public int CampaignId { get; set; }
    public Campaign Campaign { get; set; } = default!;

    public string UserId { get; set; } = string.Empty;

    public string Role { get; set; } = "Player";
}