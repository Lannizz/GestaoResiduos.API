using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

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
        }
    }
}
