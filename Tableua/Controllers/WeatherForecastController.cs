using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Tableua.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
            public IActionResult Get()
            {
                string token = GenerateToken();
                return Ok(new { token = token });
            }

            private static string GenerateToken()
            {
                const string clientID = "16bef9b0-5228-4d41-9d16-11c1f6b25140";
                const string secretId = "5682c697-d116-4b80-b081-409871dbbb5b"; // kid
                const string secretValue = "/CNTqcmqVs8V/WEXVbQnqnq9E9xjeRBCe4r20cRPuGg="; // connected app secret value
                const string username = "manit.mandaliya@tatvasoft.com";

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretValue));

                var payload = new JwtPayload
        {
            { "iss", clientID },
            { "sub", username },
            { "aud", "tableau" },
            { "jti", Guid.NewGuid().ToString() },
            { "scp", new[] { "tableau:views:embed" } },
            { "nbf", DateTimeOffset.UtcNow.ToUnixTimeSeconds() },
            { "exp", DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeSeconds() }
        };
                var header = new JwtHeader(new SigningCredentials(key, SecurityAlgorithms.HmacSha256))
        {
            { "kid", secretId },
            { "iss", clientID }
        };

                var token = new JwtSecurityToken(header, payload);
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
        }
    }
