using System.Diagnostics;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using WebUi.Models;

namespace WebUi.Controllers;

public class HomeController : Controller
{
    private readonly IApiService _apiService;

    public HomeController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        // Redirect to Login page if not authenticated
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return RedirectToAction("Login", "Auth");
        }

        // Get total employees, positions and departments from api
        var employees = await _apiService.GetAsync<List<Employee>>("/api/employees");
        var positions = await _apiService.GetAsync<List<Position>>("/api/positions");
        var departments = await _apiService.GetAsync<List<Department>>("/api/departments");

        return View(new HomeViewModel
        {
            TotalEmployees = employees.Data!.Count,
            TotalPositions = positions.Data!.Count,
            TotalDepartments = departments.Data!.Count
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
