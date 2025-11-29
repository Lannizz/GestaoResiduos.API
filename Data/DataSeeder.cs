using Microsoft.EntityFrameworkCore;
using GestaoResiduos.API.Models;

namespace GestaoResiduos.API.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (logger == null) throw new ArgumentNullException(nameof(logger));

            // Seed only if there are no TipoResiduo records.
            if (await context.TiposResiduo.AnyAsync())
            {
                logger.LogInformation("Seed: TiposResiduo already exists - skipping seed.");
                return;
            }

            var tipos = new List<TipoResiduo>
            {
                new TipoResiduo { Nome = "Plástico", Descricao = "Embalagens plásticas, garrafas PET, sacolas", CorIdentificacao = "Vermelho", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Nome = "Papel", Descricao = "Papéis, papelão, jornais, revistas", CorIdentificacao = "Azul", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Nome = "Vidro", Descricao = "Garrafas, potes, frascos de vidro", CorIdentificacao = "Verde", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Nome = "Metal", Descricao = "Latas de alumínio, ferro, aço", CorIdentificacao = "Amarelo", Reciclavel = true, Perigoso = false },
                new TipoResiduo { Nome = "Orgânico", Descricao = "Restos de alimentos, cascas, folhas", CorIdentificacao = "Marrom", Reciclavel = false, Perigoso = false },
                new TipoResiduo { Nome = "Eletrônico", Descricao = "Computadores, celulares, pilhas, baterias", CorIdentificacao = "Roxo", Reciclavel = true, Perigoso = true }
            };

            context.TiposResiduo.AddRange(tipos);
            await context.SaveChangesAsync();
            logger.LogInformation("Seed: TiposResiduo inserted ({count}).", tipos.Count);
        }
    }
}
