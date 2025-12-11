using Microsoft.AspNetCore.Mvc;
using Domain.DTOs;
using Application.Interfaces.Services;
using Domain.DTOs.ApiResponse;
using Application.Services.Models;

public class AuthController : Controller
{
    private readonly IApiService _apiService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IApiService apiService, ILogger<AuthController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity!.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterDto());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var registerResponse = await _apiService.PostAsync<RegisterDto, RegisterResponse>("/api/auth/register", model);

            if(!registerResponse.Success) throw new Exception(registerResponse.ErrorMessage);

            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            ViewData["AuthError"] = ex.Message;

            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity!.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginDto());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var loginResponse = await _apiService.PostAsync<LoginDto, LoginResponse>("/api/auth/login", model);
            
            if(!loginResponse.Success) throw new Exception(loginResponse.ErrorMessage);

            Response.Cookies.Append("JwtToken", loginResponse.Data!.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(3)
            });

            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ViewData["AuthError"] = ex.Message;
            _logger.LogError(ex, ex.ToString());

            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        Response.Cookies.Delete("JwtToken");

        return RedirectToAction("Index", "Home");
    }
}
