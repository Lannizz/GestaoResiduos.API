namespace GestaoResiduos.API.Dtos
{
    public class TipoResiduoAceitoDto
    {
        public int Id { get; set; }
        public int TipoResiduoId { get; set; }
        public string TipoResiduoNome { get; set; } = string.Empty;
        public decimal CapacidadeMaximaKg { get; set; }
        public decimal CapacidadeAtualKg { get; set; }
    }
}
