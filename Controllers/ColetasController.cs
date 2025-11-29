using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoResiduos.API.Data;
using GestaoResiduos.API.Models;
using GestaoResiduos.API.ViewModels;
using GestaoResiduos.API.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace GestaoResiduos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ColetasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ColetasController> _logger;

        public ColetasController(ApplicationDbContext context, ILogger<ColetasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // --- CRUD para Coleta ---
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<ColetaDto>>> GetColetas(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _context.Coletas.AsNoTracking().AsQueryable();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.DataAgendamento)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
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

            var result = new PagedResult<ColetaDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ColetaDto>> GetColeta(int id)
        {
            var coleta = await _context.Coletas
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

            if (coleta == null) return NotFound(new { message = "Coleta não encontrada" });
            return Ok(coleta);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ColetaDto>> PostColeta(ColetaViewModel vm)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validar existência do Ponto e TipoResiduo
            var ponto = await _context.PontosColeta.FindAsync(vm.PontoColetaId);
            if (ponto == null) return BadRequest(new { message = "PontoColetaId inválido" });
            var tipo = await _context.TiposResiduo.FindAsync(vm.TipoResiduoId);
            if (tipo == null) return BadRequest(new { message = "TipoResiduoId inválido" });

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

            var created = await _context.Coletas
                .Where(c => c.Id == coleta.Id)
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

            return CreatedAtAction(nameof(GetColeta), new { id = coleta.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutColeta(int id, ColetaViewModel vm)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var coleta = await _context.Coletas.FindAsync(id);
            if (coleta == null) return NotFound();

            coleta.PontoColetaId = vm.PontoColetaId;
            coleta.TipoResiduoId = vm.TipoResiduoId;
            coleta.DataAgendamento = vm.DataAgendamento;
            coleta.PesoColetadoKg = vm.PesoColetadoKg;
            coleta.Status = vm.Status;
            coleta.Observacoes = vm.Observacoes;
            coleta.ResponsavelColeta = vm.ResponsavelColeta;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteColeta(int id)
        {
            var coleta = await _context.Coletas.FindAsync(id);
            if (coleta == null) return NotFound();
            _context.Coletas.Remove(coleta);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static double CalcularDistancia(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            const double R = 6371; // Raio da Terra em km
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