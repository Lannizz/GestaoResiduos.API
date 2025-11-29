using GestaoResiduos.API.Dtos;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Services
{
    public interface IPontoColetaService
    {
        Task<PagedResult<PontoColetaDto>> GetPontosColetaAsync(int pageNumber, int pageSize, string? cidade, string? estado, bool? ativo);
        Task<List<PontoColetaDto>> GetPontosProximosAsync(decimal latitude, decimal longitude, double raioKm);
        Task<PontoColetaDto?> GetPontoColetaAsync(int id);
        Task<PontoColetaDto?> CreatePontoColetaAsync(PontoColetaViewModel viewModel);
        Task<bool> UpdatePontoColetaAsync(int id, PontoColetaViewModel viewModel);
        Task<bool> DeletePontoColetaAsync(int id);
    }
}
