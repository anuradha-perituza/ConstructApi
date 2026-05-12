using Microsoft.AspNetCore.Mvc;
using ConstructAPI.Services;

namespace ConstructAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DraftsController(RequestService service) : ControllerBase
{
    [HttpGet("project/{projectId:int}")]
    public async Task<IActionResult> GetByProject(int projectId) =>
        Ok(await service.GetDraftsByProjectAsync(projectId));

    [HttpPost]
    public async Task<IActionResult> Upsert([FromBody] UpsertDraftRequest req)
    {
        await service.UpsertDraftAsync(req.RequestId, req.ProjectId, req.SavedBy, req.DraftLabel);
        return NoContent();
    }

    public record UpsertDraftRequest(int RequestId, int ProjectId, int SavedBy, string? DraftLabel);
}
