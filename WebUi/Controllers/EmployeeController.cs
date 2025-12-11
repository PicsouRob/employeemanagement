using Application.Interfaces.Services;
using Application.Services.Models;
using Domain.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebUi.Controllers;

public class EmployeeController : Controller
{
    private readonly IApiService _apiService;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(IApiService apiService, ILogger<EmployeeController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _apiService.GetAsync<List<Employee>>("/api/employees");

        return View(employees.Data);
    }

    private async Task<Employee?> GetEmployee(int id)
    {
        var employee = await _apiService.GetAsync<Employee>("/api/employees/" + id);

        if (employee == null)
        {
            return null;
        }

        return employee.Data;
    }

    public async Task<IActionResult> Details(int id)
    {
        var employee = await GetEmployee(id);

        return View(employee);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var employee = await GetEmployee(id);

        var employeeDto = new EmployeeDto
        {
            Id = employee!.Id,
            Name = employee!.Name,
            DepartmentId = employee!.DepartmentId,
            PositionId = employee!.PositionId,
            StartDate = employee!.StartDate,
            Salary = employee!.Salary,
            IsActive = employee!.IsActive,
        };

        var model = await GetCreateEmployeeDto();
        model.EmployeeDto = employeeDto;

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CreateEmployeeDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _apiService.PutAsync<EmployeeDto, ApiResponse<object>>("/api/employees", model.EmployeeDto);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewData["Error"] = ex.Message;

            return View(model);
        }
    }

    private async Task<CreateEmployeeDto> GetCreateEmployeeDto()
    {
        var Departments = await _apiService.GetAsync<List<Department>>("/api/departments");
        var Positions = await _apiService.GetAsync<List<Position>>("/api/positions");

        return new CreateEmployeeDto
        {
            Departments = Departments.Data!,
            Positions = Positions.Data!,
            EmployeeDto = new EmployeeDto()
        };
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await GetCreateEmployeeDto();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _apiService.PostAsync<EmployeeDto, ApiResponse<object>>("/api/employees", model.EmployeeDto);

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
        var employee = await GetEmployee(id);

        return View(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, Employee employee)
    {
        try
        {
            await _apiService.DeleteAsync<ApiResponse<object>>("/api/employees/" + id);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewData["Error"] = ex.Message;

            return View();
        }
    }
}
