using Kolokwium3.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium3.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    
    public DbSet<Arena> Arenas { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<PlayerResult> PlayerResults { get; set; }
    public DbSet<Tournament> Tournaments { get; set; }
    public DbSet<TournamentStage> TournamentStages { get; set; }
}