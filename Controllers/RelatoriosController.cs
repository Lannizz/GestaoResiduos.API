using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoResiduos.API.Data;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RelatoriosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RelatoriosController> _logger;

        public RelatoriosController(ApplicationDbContext context, ILogger<RelatoriosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Gera um resumo agregado entre duas datas (DataInicio e DataFim).
        /// Retorna métricas agregadas usadas em relatórios ESG.
        /// </summary>
        [HttpGet("summary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<RelatorioViewModel>> GetSummary([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            if (dataInicio == default || dataFim == default || dataInicio > dataFim)
                return BadRequest(new { message = "Datas inválidas" });

            // Total coletado no período (SQLite doesn't support SUM over decimal directly)
            var totalColetadoDouble = await _context.Coletas
                .AsNoTracking()
                .Where(c => c.DataAgendamento >= dataInicio && c.DataAgendamento <= dataFim)
                .Select(c => (double?)c.PesoColetadoKg)
                .SumAsync() ?? 0.0;
            var totalColetado = (decimal)totalColetadoDouble;

            // Total reciclado: soma apenas das coletas cujo tipo de resíduo seja reciclável
            var totalRecicladoDouble = await _context.Coletas
                .AsNoTracking()
                .Where(c => c.DataAgendamento >= dataInicio && c.DataAgendamento <= dataFim && c.TipoResiduo.Reciclavel)
                .Select(c => (double?)c.PesoColetadoKg)
                .SumAsync() ?? 0.0;
            var totalReciclado = (decimal)totalRecicladoDouble;

            var totalColetas = await _context.Coletas
                .AsNoTracking()
                .CountAsync(c => c.DataAgendamento >= dataInicio && c.DataAgendamento <= dataFim);

            var pontosAtivos = await _context.PontosColeta
                .AsNoTracking()
                .CountAsync(p => p.Ativo);

            var taxa = totalColetado > 0 ? Math.Round((double)(totalReciclado / totalColetado * 100m), 2) : 0;

            // Heuristic: economia de CO2 estimada por kg reciclado (example factor)
            const decimal co2FactorKgPerKg = 0.5m; // 0.5 kg CO2 saved per kg recycled (example)
            var economiaCO2 = totalReciclado * co2FactorKgPerKg;

            var vm = new RelatorioViewModel
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                TotalColetadoKg = totalColetado,
                TotalRecicladoKg = totalReciclado,
                TotalColetas = totalColetas,
                PontosColetaAtivos = pontosAtivos,
                TaxaReciclagem = (decimal)taxa,
                EconomiaEmissaoCO2Kg = economiaCO2
            };

            return Ok(vm);
        }
    }
}
