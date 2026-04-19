using Microsoft.AspNetCore.Mvc;
using SecureBilling.Application.DTOs;
using SecureBilling.Application.Interfaces;
using SecureBilling.Core.Entities;
using SecureBilling.Core.Enums;
using SecureBilling.Application.Security;

namespace SecureBilling.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid request", errors = ModelState.Values.SelectMany(m => m.Errors) });

            var result = await _authService.LoginAsync(request);

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid request", errors = ModelState.Values.SelectMany(m => m.Errors) });

            var result = await _authService.RegisterAsync(request);

            if (result == null)
                return BadRequest(new { message = "Registration failed. Email may already exist." });

            return Ok(result);
        }
    }
}
