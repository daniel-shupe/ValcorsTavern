using System.ComponentModel.DataAnnotations;

namespace ValcorsTavern.Web.Models;

public class DiceRoll
{
    public int Id { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; } = default!;

    [Required]
    [StringLength(50)]
    public string Expression { get; set; } = string.Empty;

    public int Total { get; set; }

    [StringLength(500)]
    public string Breakdown { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}