using GestaoResiduos.API.Dtos;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Services
{
    public interface IColetaService
    {
        Task<List<ColetaDto>> GetColetasAsync();
        Task<ColetaDto?> GetColetaAsync(int id);
        Task<ColetaDto?> CreateColetaAsync(ColetaViewModel viewModel);
        Task<bool> UpdateColetaAsync(int id, ColetaViewModel viewModel);
        Task<bool> DeleteColetaAsync(int id);
    }
}
