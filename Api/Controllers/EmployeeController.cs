using Domain.Entities;
using Api.Filters;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Domain.DTOs;

[Route("api/[controller]s")]
[ApiController]
[RequireAuthFilter]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService) => _employeeService = employeeService;

    private Employee DtoToEmployee(EmployeeDto employeeDto)
    {
        var employee = new Employee
        {
            Name = employeeDto.Name,
            DepartmentId = employeeDto.DepartmentId,
            PositionId = employeeDto.PositionId,
            StartDate = employeeDto.StartDate,
            Salary = employeeDto.Salary,
            IsActive = employeeDto.IsActive
        };

        return employee;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllEmployees()
        => Ok(await _employeeService.GetAllEmployeesAsync());

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        var employee = await _employeeService.GeEmployeeByIdAsync(id);

        return employee == null 
            ? NotFound(new { Message = "No existe empleado con ese id" }) 
            : Ok(employee);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeByName(string name)
    {
        if(string.IsNullOrWhiteSpace(name)) return BadRequest(new { Message = "El nombre es obligatorio" });

        var employee = await _employeeService.GetEmployeeByNameAsync(name);

        return employee == null 
            ? NotFound(new { Message = "No existe empleado con ese nombre" }) 
            : Ok(employee);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Employee), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto employeeDto)
    {
        var employee = DtoToEmployee(employeeDto);

        await _employeeService.CreateEmployeeAsync(employee);

        return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeDto employeeDto)
    {
        var employee = DtoToEmployee(employeeDto);

        await _employeeService.UpdateEmployeeAsync(employee);

        return Ok(new { Message = "Empleado actualizado con exito" });
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        await _employeeService.DeleteEmployeeAsync(id);

        return Ok(new { Message = "Empleado eliminado con exito" });
    }
}
