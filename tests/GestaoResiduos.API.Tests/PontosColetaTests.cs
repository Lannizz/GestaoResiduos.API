using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using GestaoResiduos.API.Dtos;
using GestaoResiduos.API.ViewModels;

namespace GestaoResiduos.API.Tests
{
    public class PontosColetaTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public PontosColetaTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetPontosColeta_ReturnsHttpStatusCode200()
        {
            // Arrange
            var request = "/api/PontosColeta?pageNumber=1&pageSize=1";

            // Act
            var response = await _client.GetAsync(request);

            // Assert
            response.EnsureSuccessStatusCode(); // 200
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetPontoColeta_WithValidId_ReturnsOk()
        {
            // Act: Get a ponto (assume some exist from seed)
            var response = await _client.GetAsync("/api/PontosColeta?pageNumber=1&pageSize=1");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<dynamic>(content, options);

            // Assert: Should find points or return empty list
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetPontoColeta_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/PontosColeta/999999");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostPontoColeta_WithoutAuth_ReturnsForbidden()
        {
            // Arrange
            var viewModel = new PontoColetaViewModel
            {
                Nome = "Novo Ponto",
                Endereco = "Rua Teste",
                Cidade = "São Paulo",
                Estado = "SP",
                CEP = "01310-100",
                Latitude = -23.550m,
                Longitude = -46.633m,
                Ativo = true,
                Telefone = "1133334444",
                Email = "ponto@test.com",
                TiposResiduosAceitosIds = new List<int> { 1 }
            };

            var json = JsonSerializer.Serialize(viewModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/PontosColeta", content);

            // Assert: Should require auth (401 Unauthorized)
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
