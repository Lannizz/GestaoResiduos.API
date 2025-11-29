using System.ComponentModel.DataAnnotations;

namespace GestaoResiduos.API.ViewModels
{
    public class PontoColetaViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(200, MinimumLength = 3)]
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
        [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "CEP inválido")]
        public string CEP { get; set; } = string.Empty;

        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Range(-180, 180)]
        public decimal Longitude { get; set; }

        public bool Ativo { get; set; } = true;

        [Phone]
        public string? Telefone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public List<int> TiposResiduosAceitosIds { get; set; } = new();
    }
}