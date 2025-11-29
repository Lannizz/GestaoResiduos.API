using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace GestaoResiduos.API.Tests
{
    public class PontosColetaTests : IClassFixture<TestingWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public PontosColetaTests(TestingWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetPontosColeta_ReturnsHttpStatusCode200()
        {
            var request = "/api/PontosColeta?pageNumber=1&pageSize=1";

            // Act
            var response = await _client.GetAsync(request);

            // Assert
            response.EnsureSuccessStatusCode(); // 200
        }
    }
}
