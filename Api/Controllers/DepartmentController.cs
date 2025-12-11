using Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Api.Filters;
using Application.Interfaces.Services;
using Domain.DTOs;

[Route("api/[controller]s")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[RequireAuthFilter]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService) => _departmentService = departmentService;

    private Department DtoToDepartment(DepartmentDto departmentDto)
    {
        var department = new Department
        {
            Id = departmentDto.Id,
            Name = departmentDto.Name,
            Employees = departmentDto.Employees.Select(e => new Employee { Id = e.Id, Name = e.Name }).ToList()
        };

        return department;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Department>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllDepartments()
        => Ok(await _departmentService.GetAllDepartmentsAsync());

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Department), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDepartmentById(int id)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(id);

        return department == null
            ? NotFound(new { Message = "No existe departamento con ese id" })
            : Ok(department);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<Department>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDepartmentByName(string name)
    {
        if(string.IsNullOrWhiteSpace(name)) return BadRequest(new { Message = "El nombre es obligatorio" });

        var department = await _departmentService.GetDepartmentByNameAsync(name);

        return department == null
            ? NotFound(new { Message = "No existe departamento con ese nombre" })
            : Ok(department);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Department), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDto departmentDto)
    {
        var department = DtoToDepartment(departmentDto);
        await _departmentService.CreateDepartmentAsync(department);

        return CreatedAtAction(nameof(GetDepartmentById), new { id = department.Id }, department);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Department), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentDto departmentDto)
    {
        var department = DtoToDepartment(departmentDto);

        await _departmentService.UpdateDepartmentAsync(department);

        return Ok(new { Message = "Departamento actualizado con exito" });
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        await _departmentService.DeleteDepartmentAsync(id);

        return Ok(new { Message = "Departamento eliminado con exito" });
    }
}
