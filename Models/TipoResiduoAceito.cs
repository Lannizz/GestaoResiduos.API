using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoResiduos.API.Models
{
    public class TipoResiduoAceito
    {
        [Key]
        [DatabaseGenerated(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int PontoColetaId { get; set; }
        public PontoColeta PontoColeta { get; set; } = null!;

        public int TipoResiduoId { get; set; }
        public TipoResiduo TipoResiduo { get; set; } = null!;

        [Column(TypeName = "decimal(12,2)")]
        public decimal CapacidadeMaximaKg { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal CapacidadeAtualKg { get; set; }

        public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
    }
}