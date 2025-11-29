using Microsoft.AspNetCore.Mvc;
using GestaoResiduos.API.Utils;

namespace GestaoResiduos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Gera um token JWT de teste para desenvolvimento.
        /// Em produção, use um sistema de autenticação real (Active Directory, OAuth2, etc.)
        /// </summary>
        [HttpPost("test-token")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetTestToken()
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var secretKey = jwtSettings.GetValue<string>("SecretKey") ?? "your-secret-key-change-in-production-min-32-chars!";
            var issuer = jwtSettings.GetValue<string>("Issuer") ?? "GestaoResiduosAPI";
            var audience = jwtSettings.GetValue<string>("Audience") ?? "GestaoResiduosClient";
            var expirationMinutes = jwtSettings.GetValue<int>("ExpirationMinutes", 60);

            var token = JwtTokenGenerator.GenerateTestToken(secretKey, issuer, audience, expirationMinutes);

            return Ok(new { token, expiresIn = expirationMinutes * 60 });
        }
    }
}
