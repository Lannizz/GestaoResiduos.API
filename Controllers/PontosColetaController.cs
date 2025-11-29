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
    public class PontosColetaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PontosColetaController> _logger;

        public PontosColetaController(ApplicationDbContext context, ILogger<PontosColetaController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Lista pontos de coleta com paginação e filtros avançados
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<PontoColetaDto>>> GetPontosColeta(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? cidade = null,
            [FromQuery] string? estado = null,
            [FromQuery] bool? ativo = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _context.PontosColeta.AsQueryable();

            // Aplicar filtros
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

            var result = new PagedResult<PontoColetaDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return Ok(result);
        }

        /// <summary>
        /// Busca pontos de coleta próximos a uma localização
        /// </summary>
        [HttpGet("proximos")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PontoColetaDto>>> GetPontosProximos(
            [FromQuery] decimal latitude,
            [FromQuery] decimal longitude,
            [FromQuery] double raioKm = 10)
        {
            // Fórmula de Haversine simplificada para cálculo de distância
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

            var pontosProximos = pontos
                .Select(p => new
                {
                    Ponto = p,
                    Distancia = CalcularDistancia(latitude, longitude, p.Latitude, p.Longitude)
                })
                .Where(x => x.Distancia <= raioKm)
                .OrderBy(x => x.Distancia)
                .Select(x => x.Ponto)
                .ToList();

            return Ok(pontosProximos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PontoColetaDto>> GetPontoColeta(int id)
        {
            var ponto = await _context.PontosColeta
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

            if (ponto == null)
                return NotFound(new { message = "Ponto de coleta não encontrado" });

            return Ok(ponto);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PontoColetaDto>> PostPontoColeta(PontoColetaViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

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

            // Adicionar tipos de resíduos aceitos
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

            var created = await _context.PontosColeta
                .Where(p => p.Id == ponto.Id)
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

            return CreatedAtAction(nameof(GetPontoColeta), new { id = ponto.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutPontoColeta(int id, PontoColetaViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ponto = await _context.PontosColeta.FindAsync(id);
            if (ponto == null)
                return NotFound();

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
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeletePontoColeta(int id)
        {
            var ponto = await _context.PontosColeta
                .Include(p => p.TiposResiduosAceitos)
                .Include(p => p.Coletas)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (ponto == null)
                return NotFound();

            // If there are any scheduled/recorded coletas, block deletion to avoid orphaning records
            if (ponto.Coletas != null && ponto.Coletas.Any())
            {
                return Conflict(new { message = "Não é possível remover o ponto de coleta enquanto existirem coletas associadas. Remova ou re-atribua as coletas primeiro." });
            }

            // Remove accepted residue types (cascade configured, but remove explicitly to be safe)
            if (ponto.TiposResiduosAceitos != null && ponto.TiposResiduosAceitos.Any())
            {
                _context.TiposResiduosAceitos.RemoveRange(ponto.TiposResiduosAceitos);
            }

            _context.PontosColeta.Remove(ponto);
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