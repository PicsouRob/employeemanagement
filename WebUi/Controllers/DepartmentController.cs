using Application.Interfaces.Services;
using Application.Services.Models;
using Domain.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebUi.Controllers;

public class DepartmentController : Controller
{
    private readonly IApiService _apiService;
    private readonly ILogger<DepartmentController> _logger;

    public DepartmentController(IApiService apiService, ILogger<DepartmentController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var departments = await _apiService.GetAsync<List<Department>>("/api/departments");

        return View(departments.Data);
    }

    private async Task<Department?> GetDepartment(int id)
    {
        var department = await _apiService.GetAsync<Department>("/api/departments/" + id);

        if (department == null)
        {
            return null;
        }

        return department.Data;
    }

    public async Task<IActionResult> Details(int id)
    {
        var department = await GetDepartment(id);

        return View(department);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department = await GetDepartment(id);

        var departmentDto = new DepartmentDto
        {
            Id = department!.Id,
            Name = department!.Name,
            Employees = department!.Employees.Select(e => new EmployeeDto { Id = e.Id, Name = e.Name }).ToList()
        };

        return View(departmentDto);
    }

    [HttpPut]
    public async Task<IActionResult> Edit(int id, DepartmentDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var department = new Department
            {
                Id = id,
                Name = model.Name,
                Employees = model.Employees.Select(e => new Employee { Id = e.Id, Name = e.Name }).ToList()
            };

            var result = await _apiService.PutAsync<Department, ApiResponse<object>>("/api/departments/" + id, department);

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
    public IActionResult Create()
    {
        return View(new DepartmentDto());
    }

    [HttpPost]
    public async Task<IActionResult> Create(DepartmentDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var result = await _apiService.PostAsync<DepartmentDto, ApiResponse<object>>("/api/departments", model);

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
        var department = await GetDepartment(id);

        return View(department);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, Department department)
    {
        try
        {
            var result = await _apiService.DeleteAsync<ApiResponse<object>>("/api/departments/" + id);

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
