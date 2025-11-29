using Microsoft.EntityFrameworkCore;
using GestaoResiduos.API.Data;
using GestaoResiduos.API.Dtos;
using GestaoResiduos.API.Models;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Services
{
    public class ColetaService : IColetaService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ColetaService> _logger;

        public ColetaService(ApplicationDbContext context, ILogger<ColetaService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ColetaDto>> GetColetasAsync()
        {
            return await _context.Coletas
                .OrderByDescending(c => c.DataAgendamento)
                .Select(c => new ColetaDto
                {
                    Id = c.Id,
                    PontoColetaId = c.PontoColetaId,
                    PontoColetaNome = c.PontoColeta.Nome,
                    TipoResiduoId = c.TipoResiduoId,
                    TipoResiduoNome = c.TipoResiduo.Nome,
                    DataAgendamento = c.DataAgendamento,
                    PesoColetadoKg = c.PesoColetadoKg,
                    Status = c.Status,
                    Observacoes = c.Observacoes,
                    ResponsavelColeta = c.ResponsavelColeta
                })
                .ToListAsync();
        }

        public async Task<ColetaDto?> GetColetaAsync(int id)
        {
            return await _context.Coletas
                .Where(c => c.Id == id)
                .Select(c => new ColetaDto
                {
                    Id = c.Id,
                    PontoColetaId = c.PontoColetaId,
                    PontoColetaNome = c.PontoColeta.Nome,
                    TipoResiduoId = c.TipoResiduoId,
                    TipoResiduoNome = c.TipoResiduo.Nome,
                    DataAgendamento = c.DataAgendamento,
                    PesoColetadoKg = c.PesoColetadoKg,
                    Status = c.Status,
                    Observacoes = c.Observacoes,
                    ResponsavelColeta = c.ResponsavelColeta
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ColetaDto?> CreateColetaAsync(ColetaViewModel vm)
        {
            // Validate references
            var ponto = await _context.PontosColeta.FindAsync(vm.PontoColetaId);
            if (ponto == null)
                throw new ArgumentException("PontoColetaId inválido");

            var tipo = await _context.TiposResiduo.FindAsync(vm.TipoResiduoId);
            if (tipo == null)
                throw new ArgumentException("TipoResiduoId inválido");

            var coleta = new Coleta
            {
                PontoColetaId = vm.PontoColetaId,
                TipoResiduoId = vm.TipoResiduoId,
                DataAgendamento = vm.DataAgendamento,
                PesoColetadoKg = vm.PesoColetadoKg,
                Status = vm.Status,
                Observacoes = vm.Observacoes,
                ResponsavelColeta = vm.ResponsavelColeta
            };

            _context.Coletas.Add(coleta);
            await _context.SaveChangesAsync();

            return await GetColetaAsync(coleta.Id);
        }

        public async Task<bool> UpdateColetaAsync(int id, ColetaViewModel vm)
        {
            var coleta = await _context.Coletas.FindAsync(id);
            if (coleta == null)
                return false;

            // Validate references
            var ponto = await _context.PontosColeta.FindAsync(vm.PontoColetaId);
            if (ponto == null)
                throw new ArgumentException("PontoColetaId inválido");

            var tipo = await _context.TiposResiduo.FindAsync(vm.TipoResiduoId);
            if (tipo == null)
                throw new ArgumentException("TipoResiduoId inválido");

            coleta.PontoColetaId = vm.PontoColetaId;
            coleta.TipoResiduoId = vm.TipoResiduoId;
            coleta.DataAgendamento = vm.DataAgendamento;
            coleta.PesoColetadoKg = vm.PesoColetadoKg;
            coleta.Status = vm.Status;
            coleta.Observacoes = vm.Observacoes;
            coleta.ResponsavelColeta = vm.ResponsavelColeta;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteColetaAsync(int id)
        {
            var coleta = await _context.Coletas.FindAsync(id);
            if (coleta == null)
                return false;

            _context.Coletas.Remove(coleta);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
