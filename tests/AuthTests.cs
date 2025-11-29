using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace GestaoResiduos.API.Tests
{
    public class AuthTests : IClassFixture<TestingWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public AuthTests(TestingWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetTestToken_ReturnsHttpStatusCode200()
        {
            // Arrange
            var request = "/api/Auth/test-token";

            // Act
            var response = await _client.PostAsync(request, null);

            // Assert
            response.EnsureSuccessStatusCode(); // 200
        }
    }
}
