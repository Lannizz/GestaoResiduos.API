using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using GestaoResiduos.API.Models;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Tests
{
    public class ColetasTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ColetasTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetColetas_ReturnsHttpStatusCode200()
        {
            // Arrange
            var request = "/api/Coletas";

            // Act
            var response = await _client.GetAsync(request);

            // Assert
            response.EnsureSuccessStatusCode(); // 200
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetColeta_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/Coletas/999999");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostColeta_WithoutAuth_ReturnsForbidden()
        {
            // Arrange
            var viewModel = new ColetaViewModel
            {
                PontoColetaId = 1,
                TipoResiduoId = 1,
                DataAgendamento = System.DateTime.UtcNow.AddDays(1),
                PesoColetadoKg = 100,
                Status = StatusColeta.Agendada,
                Observacoes = "Teste",
                ResponsavelColeta = "Testador"
            };

            var json = JsonSerializer.Serialize(viewModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/Coletas", content);

            // Assert: Should require auth (401 Unauthorized)
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
