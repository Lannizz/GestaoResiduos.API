using GestaoResiduos.API.Models;

namespace GestaoResiduos.API.Dtos
{
    public class ColetaDto
    {
        public int Id { get; set; }
        public int PontoColetaId { get; set; }
        public string PontoColetaNome { get; set; } = string.Empty;
        public int TipoResiduoId { get; set; }
        public string TipoResiduoNome { get; set; } = string.Empty;
        public DateTime DataAgendamento { get; set; }
        public decimal PesoColetadoKg { get; set; }
        public StatusColeta Status { get; set; }
        public string? Observacoes { get; set; }
        public string? ResponsavelColeta { get; set; }
    }
}
