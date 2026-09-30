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

        public DbSet<Administrateur> Administrateur { set; get; }
        public DbSet<Equipe> Equipe { set; get; }
        public DbSet<Jeu> Jeu { set; get; }
        public DbSet<Joueurs> Joueur { set; get; }
        public DbSet<Matchs> Matchs { set; get; }
        public DbSet<Organisateur> Organisateur { set; get; }
        public DbSet<Round> Round { set; get; }
        public DbSet<Tournoi> Tournoi { set; get; }
        public DbSet<Tournoi> evenement { set; get; }

        /*protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<>
        }*/

    }

}
