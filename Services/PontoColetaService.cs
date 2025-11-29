using Microsoft.EntityFrameworkCore;
using GestaoResiduos.API.Data;
using GestaoResiduos.API.Dtos;
using GestaoResiduos.API.Models;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Services
{
    public class PontoColetaService : IPontoColetaService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PontoColetaService> _logger;

        public PontoColetaService(ApplicationDbContext context, ILogger<PontoColetaService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PagedResult<PontoColetaDto>> GetPontosColetaAsync(int pageNumber, int pageSize, string? cidade, string? estado, bool? ativo)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _context.PontosColeta.AsQueryable();

            if (!string.IsNullOrEmpty(cidade))
                query = query.Where(p => p.Cidade.Contains(cidade));

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(p => p.Estado == estado);

            if (ativo.HasValue)
                query = query.Where(p => p.Ativo == ativo.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(p => p.Nome)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PontoColetaDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Endereco = p.Endereco,
                    Cidade = p.Cidade,
                    Estado = p.Estado,
                    CEP = p.CEP,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    Ativo = p.Ativo,
                    Telefone = p.Telefone,
                    Email = p.Email,
                    TiposResiduosAceitos = p.TiposResiduosAceitos
                        .Select(t => new TipoResiduoAceitoDto
                        {
                            Id = t.Id,
                            TipoResiduoId = t.TipoResiduoId,
                            TipoResiduoNome = t.TipoResiduo.Nome,
                            CapacidadeMaximaKg = t.CapacidadeMaximaKg,
                            CapacidadeAtualKg = t.CapacidadeAtualKg
                        })
                        .ToList()
                })
                .ToListAsync();

            return new PagedResult<PontoColetaDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<PontoColetaDto>> GetPontosProximosAsync(decimal latitude, decimal longitude, double raioKm = 10)
        {
            var pontos = await _context.PontosColeta
                .Where(p => p.Ativo)
                .Select(p => new PontoColetaDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Endereco = p.Endereco,
                    Cidade = p.Cidade,
                    Estado = p.Estado,
                    CEP = p.CEP,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    Ativo = p.Ativo,
                    Telefone = p.Telefone,
                    Email = p.Email,
                    TiposResiduosAceitos = p.TiposResiduosAceitos.Select(t => new TipoResiduoAceitoDto
                    {
                        Id = t.Id,
                        TipoResiduoId = t.TipoResiduoId,
                        TipoResiduoNome = t.TipoResiduo.Nome,
                        CapacidadeMaximaKg = t.CapacidadeMaximaKg,
                        CapacidadeAtualKg = t.CapacidadeAtualKg
                    }).ToList()
                })
                .ToListAsync();

            return pontos
                .Select(p => new
                {
                    Ponto = p,
                    Distancia = CalcularDistancia(latitude, longitude, p.Latitude, p.Longitude)
                })
                .Where(x => x.Distancia <= raioKm)
                .OrderBy(x => x.Distancia)
                .Select(x => x.Ponto)
                .ToList();
        }

        public async Task<PontoColetaDto?> GetPontoColetaAsync(int id)
        {
            return await _context.PontosColeta
                .Where(p => p.Id == id)
                .Select(p => new PontoColetaDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Endereco = p.Endereco,
                    Cidade = p.Cidade,
                    Estado = p.Estado,
                    CEP = p.CEP,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    Ativo = p.Ativo,
                    Telefone = p.Telefone,
                    Email = p.Email,
                    TiposResiduosAceitos = p.TiposResiduosAceitos.Select(t => new TipoResiduoAceitoDto
                    {
                        Id = t.Id,
                        TipoResiduoId = t.TipoResiduoId,
                        TipoResiduoNome = t.TipoResiduo.Nome,
                        CapacidadeMaximaKg = t.CapacidadeMaximaKg,
                        CapacidadeAtualKg = t.CapacidadeAtualKg
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PontoColetaDto?> CreatePontoColetaAsync(PontoColetaViewModel viewModel)
        {
            var ponto = new PontoColeta
            {
                Nome = viewModel.Nome,
                Endereco = viewModel.Endereco,
                Cidade = viewModel.Cidade,
                Estado = viewModel.Estado,
                CEP = viewModel.CEP,
                Latitude = viewModel.Latitude,
                Longitude = viewModel.Longitude,
                Ativo = viewModel.Ativo,
                Telefone = viewModel.Telefone,
                Email = viewModel.Email
            };

            _context.PontosColeta.Add(ponto);
            await _context.SaveChangesAsync();

            if (viewModel.TiposResiduosAceitosIds.Any())
            {
                foreach (var tipoId in viewModel.TiposResiduosAceitosIds)
                {
                    _context.TiposResiduosAceitos.Add(new TipoResiduoAceito
                    {
                        PontoColetaId = ponto.Id,
                        TipoResiduoId = tipoId,
                        CapacidadeMaximaKg = 1000,
                        CapacidadeAtualKg = 0
                    });
                }
                await _context.SaveChangesAsync();
            }

            return await GetPontoColetaAsync(ponto.Id);
        }

        public async Task<bool> UpdatePontoColetaAsync(int id, PontoColetaViewModel viewModel)
        {
            var ponto = await _context.PontosColeta.FindAsync(id);
            if (ponto == null)
                return false;

            ponto.Nome = viewModel.Nome;
            ponto.Endereco = viewModel.Endereco;
            ponto.Cidade = viewModel.Cidade;
            ponto.Estado = viewModel.Estado;
            ponto.CEP = viewModel.CEP;
            ponto.Latitude = viewModel.Latitude;
            ponto.Longitude = viewModel.Longitude;
            ponto.Ativo = viewModel.Ativo;
            ponto.Telefone = viewModel.Telefone;
            ponto.Email = viewModel.Email;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePontoColetaAsync(int id)
        {
            var ponto = await _context.PontosColeta
                .Include(p => p.TiposResiduosAceitos)
                .Include(p => p.Coletas)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (ponto == null)
                return false;

            if (ponto.Coletas != null && ponto.Coletas.Any())
                throw new InvalidOperationException("Não é possível remover o ponto de coleta enquanto existirem coletas associadas.");

            if (ponto.TiposResiduosAceitos != null && ponto.TiposResiduosAceitos.Any())
                _context.TiposResiduosAceitos.RemoveRange(ponto.TiposResiduosAceitos);

            _context.PontosColeta.Remove(ponto);
            await _context.SaveChangesAsync();
            return true;
        }

        private static double CalcularDistancia(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            const double R = 6371;
            var dLat = ToRadians((double)(lat2 - lat1));
            var dLon = ToRadians((double)(lon2 - lon1));
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians((double)lat1)) * Math.Cos(ToRadians((double)lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180;
    }
}
