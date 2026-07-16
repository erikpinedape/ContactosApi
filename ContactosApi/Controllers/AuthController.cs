using System.Threading.Tasks;
using ContactosApi.DTOs;
using ContactosApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContactosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var response = await _authService.LoginAsync(dto);

            if (response == null) return Unauthorized(new { message = "Credenciales incorrectas" });

            return Ok(response);
        }
    }
}