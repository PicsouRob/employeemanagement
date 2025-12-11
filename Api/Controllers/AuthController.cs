using Application.Interfaces.Services;
using Domain.DTOs;
using Microsoft.AspNetCore.Mvc;
using Application.Services.Models;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("Login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var token = await _authService.LoginAsync(
            loginDto.Email!, loginDto.Password!, true);

        return Ok(new { Token = token });
    }

    [HttpPost("Register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var registerResponse = await _authService.RegisterAsync(
            registerDto.Name!, registerDto.Email!, registerDto.Password!, true);

        return Ok(registerResponse);
    }

    [HttpPost("Logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] Users user)
    {
        await _authService.SignOutAsync();

        return Ok(new { Message = "Sesión cerrada exitosamente." });
    }
}
