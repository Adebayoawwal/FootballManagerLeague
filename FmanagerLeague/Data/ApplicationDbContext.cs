using FmanagerLeague.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FmanagerLeague.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Player> listOfPlayers { get; set; }
        public DbSet<Team> ListOfTeams { get; set; }
        public DbSet<Match> Match { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.HomeTeam1)
                .WithMany()
                .HasForeignKey(m => m.TeamId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade

            modelBuilder.Entity<Match>()
                .HasOne(m => m.AwaysTeam2)
                .WithMany()
                .HasForeignKey(m => m.TeamId2)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade
        }

    }
}
