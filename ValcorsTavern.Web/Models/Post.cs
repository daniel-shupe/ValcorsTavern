using System.ComponentModel.DataAnnotations;

namespace ValcorsTavern.Web.Models;

public class Post
{
    public int Id { get; set; }

    public int ThreadId { get; set; }
    public CampaignThread Thread { get; set; } = default!;

    public string AuthorId { get; set; } = string.Empty;
    /*[StringLength(200)]
    public string AuthorName { get; set; } = string.Empty;*/

    [Required]
    [StringLength(8000)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}