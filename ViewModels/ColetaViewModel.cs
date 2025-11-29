using System.ComponentModel.DataAnnotations;
using GestaoResiduos.API.Models;

namespace GestaoResiduos.API.ViewModels
{
    public class ColetaViewModel
    {
        public int? Id { get; set; }

        [Required]
        public int PontoColetaId { get; set; }

        [Required]
        public int TipoResiduoId { get; set; }

        [Required]
        public DateTime DataAgendamento { get; set; }

        [Range(0, 100000)]
        public decimal PesoColetadoKg { get; set; }

        public StatusColeta Status { get; set; }

        [StringLength(1000)]
        public string? Observacoes { get; set; }

        [StringLength(200)]
        public string? ResponsavelColeta { get; set; }
    }
}