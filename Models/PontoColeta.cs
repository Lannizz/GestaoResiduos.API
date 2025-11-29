using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoResiduos.API.Models
{
    public class PontoColeta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(200)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Endereço é obrigatório")]
        [StringLength(500)]
        public string Endereco { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Cidade { get; set; } = string.Empty;

        [Required]
        [StringLength(2)]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [StringLength(9)]
        public string CEP { get; set; } = string.Empty;

        [Column(TypeName = "decimal(9,6)")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal Longitude { get; set; }

        public bool Ativo { get; set; } = true;

        [StringLength(20)]
        public string? Telefone { get; set; }

        [EmailAddress]
        [StringLength(200)]
        public string? Email { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public ICollection<TipoResiduoAceito> TiposResiduosAceitos { get; set; } = new List<TipoResiduoAceito>();
        public ICollection<Coleta> Coletas { get; set; } = new List<Coleta>();
    }
}