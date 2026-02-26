using EstudoCobranca.API.Models;
using EstudoCobranca.API.Util;
using Microsoft.AspNetCore.Mvc;

namespace EstudoCobranca.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        // login mock
        if (request.Cpf == "12345678900" && request.Senha == "123")
        {
            var token = JwtTokenGerador.GerarToken(request.Cpf, _config);
            return Ok(new { token });
        }

        return Unauthorized();
    }
}