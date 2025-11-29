using System.Collections.Generic;

namespace GestaoResiduos.API.Dtos
{
    public class PontoColetaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string CEP { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public bool Ativo { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public List<TipoResiduoAceitoDto> TiposResiduosAceitos { get; set; } = new();
    }
}
