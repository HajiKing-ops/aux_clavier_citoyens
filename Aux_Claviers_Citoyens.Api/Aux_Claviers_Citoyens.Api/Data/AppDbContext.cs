using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { 
        }

        public DbSet<Proposer> Proposer { set; get; }
        public DbSet<Equipe> Equipe { set; get; }
        public DbSet<Jeu> Jeu { set; get; }
        public DbSet<Joueurs> Joueurs { set; get; }
        public DbSet<Matchs> Matchs { set; get; }
        public DbSet<Utilisateur> Utilisateur { set; get; }
        public DbSet<l_appartenance> l_appartenance { set; get; }
        public DbSet<Participer> Participer { set; get; }

        public DbSet<Round> Round { set; get; }
        public DbSet<Tournoi> Tournoi { set; get; }
        public DbSet<Evenement> Evenement { set; get; }
        public DbSet<RefreshToken> RefreshToken { set; get; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<l_appartenance>()
               .HasKey(r => new { r.Id_joueurs, r.Id_equipe });
        }

    }

}
