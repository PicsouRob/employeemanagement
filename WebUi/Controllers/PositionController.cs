using Application.Interfaces.Services;
using Application.Services.Models;
using Domain.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebUi.Controllers;

public class PositionController : Controller
{
    private readonly IApiService _apiService;
    private readonly ILogger<PositionController> _logger;

    public PositionController(IApiService apiService, ILogger<PositionController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    private Position DtoToPosition(PositionDto positionDto)
    {
        var postiton = new Position
        {
            Id = positionDto.Id,
            Title = positionDto.Title,
        };

        return postiton;
    }

    public async Task<IActionResult> Index()
    {
        var positions = await _apiService.GetAsync<List<Position>>("/api/positions");

        return View(positions.Data);
    }

    private async Task<Position?> GetPosition(int id)
    {
        var position = await _apiService.GetAsync<Position>("/api/positions/" + id);

        if (position == null)
        {
            return null;
        }

        _logger.LogInformation($"Posición obtenida con exito: {position.Data!.ToString()}");

        return position.Data!;
    }

    public async Task<IActionResult> Details(int id)
    {
        var position = await GetPosition(id);

        return View(position);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var position = await GetPosition(id);
        var positionDto = new PositionDto
        {
            Id = position!.Id,
            Title = position!.Title,
            Employees = position!.Employees.Select(e => new EmployeeDto { Id = e.Id, Name = e.Name }).ToList()
        };

        return View(positionDto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PositionDto positionDto)
    {
        if (!ModelState.IsValid)
        {
            return View(positionDto);
        }

        try
        {
            var result = await _apiService.PutAsync<PositionDto, ApiResponse<object>>("/api/positions/" + id, positionDto);
            
            if (!result.Success) throw new Exception(result.ErrorMessage);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewData["Error"] = ex.Message;

            return View(positionDto);
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PositionDto());
    }

    [HttpPost]
    public async Task<IActionResult> Create(PositionDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var position = DtoToPosition(model);
            var result = await _apiService.PostAsync<Position, ApiResponse<object>>("/api/positions", position);

            if (!result.Success) throw new Exception(result.ErrorMessage);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewData["Error"] = ex.Message;

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var position = await GetPosition(id);

        return View(position);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, Position position)
    {
        try
        {
            var result = await _apiService.DeleteAsync<ApiResponse<object>>("/api/positions/" + id);

            if (!result.Success) throw new Exception(result.ErrorMessage);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewData["Error"] = ex.Message;

            return View();
        }
    }
}
