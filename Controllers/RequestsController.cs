using Microsoft.AspNetCore.Mvc;
using ConstructAPI.DTOs;
using ConstructAPI.Services;

namespace ConstructAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController(RequestService service) : ControllerBase
{
    [HttpGet("project/{projectId:int}")]
    public async Task<IActionResult> GetByProject(int projectId, [FromQuery] string? status = null) =>
        Ok(await service.GetByProjectAsync(projectId, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await service.GetByIdAsync(id);
        return request is null ? NotFound() : Ok(request);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequestDto dto)
    {
        var (requestId, requestNumber) = await service.CreateAsync(dto);
        var created = await service.GetByIdAsync(requestId);
        return CreatedAtAction(nameof(GetById), new { id = requestId }, created);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRequestStatusDto dto)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await service.UpdateStatusAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] int deletedBy)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing is null) return NotFound();
        await service.DeleteAsync(id, deletedBy);
        return NoContent();
    }

    [HttpPatch("{id:int}/autosave")]
    public async Task<IActionResult> AutoSave(int id, [FromBody] AutoSaveRequestDto dto)
    {
        await service.AutoSaveAsync(id, dto);
        return NoContent();
    }
}
