using Aux_Claviers_Citoyens.Api.Models.Entities;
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

            modelBuilder.Entity<Participer>()
                .HasKey(p => new { p.Id_equipe, p.Id_match });
            modelBuilder.Entity<Proposer>()
                .HasKey(p => new { p.Id_jeu, p.Id_evenement });

            // Models explicitly remove dependents before their principals.
            modelBuilder.Entity<Participer>().HasOne<Matchs>().WithMany()
                .HasForeignKey(p => p.Id_match).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Participer>().HasOne<Equipe>().WithMany()
                .HasForeignKey(p => p.Id_equipe).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<l_appartenance>().HasOne<Equipe>().WithMany()
                .HasForeignKey(a => a.Id_equipe).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<l_appartenance>().HasOne<Joueurs>().WithMany()
                .HasForeignKey(a => a.Id_joueurs).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Matchs>().HasOne<Round>().WithMany()
                .HasForeignKey(m => m.Id).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Round>().HasOne<Tournoi>().WithMany()
                .HasForeignKey(r => r.Id_tournoi).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Equipe>().HasOne<Tournoi>().WithMany()
                .HasForeignKey(e => e.Id_tournoi).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Tournoi>().HasOne<Jeu>().WithMany()
                .HasForeignKey(t => t.Id_jeu).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Proposer>().HasOne<Jeu>().WithMany()
                .HasForeignKey(p => p.Id_jeu).OnDelete(DeleteBehavior.ClientNoAction);
            modelBuilder.Entity<Proposer>().HasOne<Evenement>().WithMany()
                .HasForeignKey(p => p.Id_evenement).OnDelete(DeleteBehavior.ClientNoAction);
        }

    }

}
