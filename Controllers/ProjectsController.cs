using Microsoft.AspNetCore.Mvc;
using ConstructAPI.DTOs;
using ConstructAPI.Services.Interfaces;

namespace ConstructAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController(IProjectService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await service.GetAllProjectsAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await service.GetProjectByIdAsync(id);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
    {
        var id = await service.CreateProjectAsync(dto);
        var created = await service.GetProjectByIdAsync(id);
        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectDto dto)
    {
        var existing = await service.GetProjectByIdAsync(id);
        if (existing is null) return NotFound();
        await service.UpdateProjectAsync(id, dto);
        return NoContent();
    }
}
