using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoResiduos.API.Models
{
    public class TipoResiduo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descricao { get; set; }

        [StringLength(50)]
        public string? CorIdentificacao { get; set; }

        public bool Reciclavel { get; set; }

        public bool Perigoso { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public ICollection<TipoResiduoAceito> PontosColetaAceitos { get; set; } = new List<TipoResiduoAceito>();
        public ICollection<Coleta> Coletas { get; set; } = new List<Coleta>();
    }
}