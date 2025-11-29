using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace GestaoResiduos.API.Tests
{
    public class RelatoriosTests : IClassFixture<TestingWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public RelatoriosTests(TestingWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetSummary_ReturnsHttpStatusCode200()
        {
            // Arrange - use a wide date range to include seeded data
            var start = System.DateTime.UtcNow.AddYears(-5).ToString("o");
            var end = System.DateTime.UtcNow.ToString("o");
            var request = $"/api/Relatorios/summary?dataInicio={System.Net.WebUtility.UrlEncode(start)}&dataFim={System.Net.WebUtility.UrlEncode(end)}";

            // Act
            var response = await _client.GetAsync(request);

            // Assert
            response.EnsureSuccessStatusCode(); // 200
        }
    }
}
