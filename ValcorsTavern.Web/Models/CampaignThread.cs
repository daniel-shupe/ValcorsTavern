using System.ComponentModel.DataAnnotations;

namespace ValcorsTavern.Web.Models;

public class CampaignThread
{
    public int Id { get; set; }

    public int CampaignId { get; set; }
    public Campaign Campaign { get; set; } = default!;

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    public string Type { get; set; } = "Adventure";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}