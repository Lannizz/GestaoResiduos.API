using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace GestaoResiduos.API.Tests
{
    public class ColetasTests : IClassFixture<TestingWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ColetasTests(TestingWebApplicationFactory factory)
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
        }
    }
}
