using Microsoft.AspNetCore.Mvc;
using ConstructAPI.DTOs;
using ConstructAPI.Repositories.Interfaces;

namespace ConstructAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaterialsController(IMaterialRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId = null) =>
        Ok(await repo.GetAllAsync(categoryId));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest("Search term required.");
        return Ok(await repo.SearchAsync(q));
    }

    [HttpPost("lineitems")]
    public async Task<IActionResult> AddLineItem([FromBody] CreateLineItemDto dto)
    {
        var id = await repo.InsertAsync(dto);
        return Ok(new { LineItemId = id });
    }

    [HttpPut("lineitems/{id:int}")]
    public async Task<IActionResult> UpdateLineItem(int id, [FromBody] UpdateLineItemDto dto)
    {
        await repo.UpdateLineItemAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("lineitems/{id:int}")]
    public async Task<IActionResult> DeleteLineItem(int id)
    {
        await repo.DeleteLineItemAsync(id);
        return NoContent();
    }

    [HttpPost("lineitems/bulk")]
    public async Task<IActionResult> BulkInsert([FromBody] BulkInsertLineItemsDto dto)
    {
        await repo.BulkInsertLineItemsAsync(dto);
        return NoContent();
    }
}
