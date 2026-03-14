using Microsoft.EntityFrameworkCore;
using BowlingLeagueAPI.Models;

namespace BowlingLeagueAPI.Data;

/// <summary>
/// Entity Framework DbContext for the Bowling League database.
/// Connects to SQLite (BowlingLeague.sqlite) and maps Bowlers and Teams tables.
/// </summary>
public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
        : base(options) { }

    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Map Bowler entity to Bowlers table; Bowler has TeamID foreign key to Teams
        modelBuilder.Entity<Bowler>(entity =>
        {
            entity.ToTable("Bowlers");
            entity.HasKey(e => e.BowlerID);
            entity.HasOne(e => e.Team)
                .WithMany()
                .HasForeignKey(e => e.TeamID);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Teams");
            entity.HasKey(e => e.TeamID);
        });
    }
}
