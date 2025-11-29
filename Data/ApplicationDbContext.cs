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

            // Seed Data - Dados iniciais
            modelBuilder.Entity<TipoResiduo>().HasData(
                new TipoResiduo { Id = 1, Nome = "Plástico", Descricao = "Embalagens plásticas, garrafas PET, sacolas", CorIdentificacao = "Vermelho", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Id = 2, Nome = "Papel", Descricao = "Papéis, papelão, jornais, revistas", CorIdentificacao = "Azul", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Id = 3, Nome = "Vidro", Descricao = "Garrafas, potes, frascos de vidro", CorIdentificacao = "Verde", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Id = 4, Nome = "Metal", Descricao = "Latas de alumínio, ferro, aço", CorIdentificacao = "Amarelo", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Id = 5, Nome = "Orgânico", Descricao = "Restos de alimentos, cascas, folhas", CorIdentificacao = "Marrom", Reciclavel = false, Perigoso = false },
                new TipoResiduo { Id = 6, Nome = "Eletrônico", Descricao = "Computadores, celulares, pilhas, baterias", CorIdentificacao = "Roxo", Reciclavel = true, Perigoso = true }
            );
        }
    }
}