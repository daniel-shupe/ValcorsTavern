using System.ComponentModel.DataAnnotations;

namespace ValcorsTavern.Web.Models;

public class Character
{
    public int Id { get; set; }

    public int CampaignId { get; set; }
    public Campaign Campaign { get; set; } = default!;

    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Class { get; set; }

    public int Level { get; set; } = 1;

    public int XP { get; set; }

    public int HPCurrent { get; set; }

    public int HPMax { get; set; }

    public int AC { get; set; } = 10;

    [StringLength(2000)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}