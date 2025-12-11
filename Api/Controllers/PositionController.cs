using Domain.DTOs;
using Domain.Entities;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Api.Filters;

[Route("api/[controller]s")]
[ApiController]
[RequireAuthFilter]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class PositionController : ControllerBase
{
    private readonly IPositionService _positionService;

    public PositionController(IPositionService positionService) => _positionService = positionService;

    private Position DtoToPosition(PositionDto positionDto)
    {
        var position = new Position
        {
            Id = positionDto.Id,
            Title = positionDto.Title,
            Employees = positionDto.Employees.Select(e => new Employee { Id = e.Id, Name = e.Name }).ToList()
        };

        return position;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Position>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPositions()
        => Ok(await _positionService.GetAllPositionsAsync());

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Position), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPositionById(int id)
    {
        var position = await _positionService.GetPositionByIdAsync(id);

        return position == null
            ? NotFound(new { Message = "No existe posición con ese id" })
            : Ok(position);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<Position>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPositionByTitle(string title)
    {
        if(string.IsNullOrWhiteSpace(title)) return BadRequest(new { Message = "El título es obligatorio" });

        var position = await _positionService.GetPositionByTitleAsync(title);

        return position == null
            ? NotFound(new { Message = "No existe posición con ese título" })
            : Ok(position);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Position), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePosition([FromBody] PositionDto positionDto)
    {
        var position = DtoToPosition(positionDto);

        await _positionService.CreatePositionAsync(position);

        return CreatedAtAction(nameof(GetPositionById), new { id = position.Id }, position);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Position), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePosition(int id, [FromBody] PositionDto positionDto)
    {
        var position = DtoToPosition(positionDto);

        await _positionService.UpdatePositionAsync(position);

        return Ok(new { Message = "Posición actualizada con exito" });
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePosition(int id)
    {
        await _positionService.DeletePositionAsync(id);

        return Ok(new { Message = "Posición eliminada con exito" });
    }
}
