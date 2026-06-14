using FoodTastingCompetitionReportSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FoodTastingCompetitionReportSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ── Core importable tables ──────────────────────────────
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Round> Rounds { get; set; }
        public DbSet<Judge> Judges { get; set; }
        public DbSet<JudgeScore> JudgeScores { get; set; }
        public DbSet<PublicVote> PublicVotes { get; set; }
        public DbSet<CountryFlag> CountryFlags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Participant
            modelBuilder.Entity<Participant>(e =>
            {
                e.ToTable("Participant");
                e.HasKey(p => p.PartID);
            });

            // Round
            modelBuilder.Entity<Round>(e =>
            {
                e.ToTable("Round");
                e.HasKey(r => r.RoundID);
            });

            // Judge
            modelBuilder.Entity<Judge>(e =>
            {
                e.ToTable("Judge");
                e.HasKey(j => j.JudgeID);
            });

            // JudgeScore
            modelBuilder.Entity<JudgeScore>(e =>
            {
                e.ToTable("JudgeScore");
                e.HasKey(js => js.ScoreID);
            });

            // PublicVote
            modelBuilder.Entity<PublicVote>(e =>
            {
                e.ToTable("PublicVote");
                e.HasKey(pv => pv.VoteID);
            });

            // CountryFlag
            modelBuilder.Entity<CountryFlag>(e =>
            {
                e.ToTable("CountryFlag");
                e.HasKey(cf => cf.Country);
            });
        }
    }
}