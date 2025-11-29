using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoResiduos.API.Models
{
    public class Relatorio
    {
        [Key]
        [DatabaseGenerated(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalColetadoKg { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalRecicladoKg { get; set; }

        public int TotalColetas { get; set; }

        public int PontosColetaAtivos { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxaReciclagem { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal EconomiaEmissaoCO2Kg { get; set; }

        public DateTime DataGeracao { get; set; } = DateTime.UtcNow;

        [StringLength(2000)]
        public string? ObservacoesGerais { get; set; }
    }
}