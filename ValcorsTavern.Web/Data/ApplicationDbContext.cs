using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ValcorsTavern.Web.Models;

namespace ValcorsTavern.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<CampaignMember> CampaignMembers { get; set; } = default!;
    public DbSet<Character> Characters { get; set; } = default!;
    public DbSet<CampaignThread> CampaignThreads { get; set; } = default!;
    public DbSet<Post> Posts { get; set; } = default!;
    public DbSet<DiceRoll> DiceRolls { get; set; } = default!;
}
