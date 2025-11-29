using System.ComponentModel.DataAnnotations;

namespace GestaoResiduos.API.ViewModels
{
    public class RelatorioViewModel
    {
        [Required]
        public DateTime DataInicio { get; set; }

        [Required]
        public DateTime DataFim { get; set; }

        public decimal TotalColetadoKg { get; set; }
        public decimal TotalRecicladoKg { get; set; }
        public int TotalColetas { get; set; }
        public int PontosColetaAtivos { get; set; }
        public decimal TaxaReciclagem { get; set; }
        public decimal EconomiaEmissaoCO2Kg { get; set; }
        public string? ObservacoesGerais { get; set; }
    }
}