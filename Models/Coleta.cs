using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoResiduos.API.Models
{
    public enum StatusColeta
    {
        Pendente = 0,
        Agendada = 1,
        EmAndamento = 2,
        Concluida = 3,
        Cancelada = 4
    }

    public class Coleta
    {
        [Key]
        [DatabaseGenerated(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int PontoColetaId { get; set; }
        public PontoColeta PontoColeta { get; set; } = null!;

        public int TipoResiduoId { get; set; }
        public TipoResiduo TipoResiduo { get; set; } = null!;

        [Required]
        public DateTime DataAgendamento { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal PesoColetadoKg { get; set; }

        public StatusColeta Status { get; set; } = StatusColeta.Pendente;

        [StringLength(1000)]
        public string? Observacoes { get; set; }

        [StringLength(200)]
        public string? ResponsavelColeta { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    }
}
