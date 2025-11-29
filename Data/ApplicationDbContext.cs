using Microsoft.EntityFrameworkCore;
using GestaoResiduos.API.Models;

namespace GestaoResiduos.API.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PontoColeta> PontosColeta { get; set; }
        public DbSet<TipoResiduo> TiposResiduo { get; set; }
        public DbSet<TipoResiduoAceito> TiposResiduosAceitos { get; set; }
        public DbSet<Coleta> Coletas { get; set; }
        public DbSet<Relatorio> Relatorios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relacionamentos
            modelBuilder.Entity<TipoResiduoAceito>()
                .HasOne(t => t.PontoColeta)
                .WithMany(p => p.TiposResiduosAceitos)
                .HasForeignKey(t => t.PontoColetaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TipoResiduoAceito>()
                .HasOne(t => t.TipoResiduo)
                .WithMany(tr => tr.PontosColetaAceitos)
                .HasForeignKey(t => t.TipoResiduoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Coleta>()
                .HasOne(c => c.PontoColeta)
                .WithMany(p => p.Coletas)
                .HasForeignKey(c => c.PontoColetaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Coleta>()
                .HasOne(c => c.TipoResiduo)
                .WithMany(tr => tr.Coletas)
                .HasForeignKey(c => c.TipoResiduoId)
                .OnDelete(DeleteBehavior.Restrict);

            // NOTE: Initial seed was previously defined here via HasData.
            // Removed automatic model seed so that the application no longer
            // inserts 'mock' data on startup. Use the DataSeeder (called from
            // Program.cs) which inserts seed records only if the DB is empty.
        }
    }
}