using Dapper;
using Microsoft.Data.SqlClient;
using ConstructAPI.DTOs;
using ConstructAPI.Models;
using ConstructAPI.Repositories.Interfaces;

namespace ConstructAPI.Services;

public class RequestService(IRequestRepository repo, IConfiguration config)
{
    private SqlConnection CreateConnection() =>
        new(config.GetConnectionString("ConstructDB"));

    public Task<IEnumerable<MaterialRequest>> GetByProjectAsync(int projectId, string? status = null) =>
        repo.GetByProjectAsync(projectId, status);

    public Task<MaterialRequest?> GetByIdAsync(int requestId) =>
        repo.GetByIdAsync(requestId);

    public Task<(int RequestId, string RequestNumber)> CreateAsync(CreateRequestDto dto) =>
        repo.InsertAsync(dto);

    public Task UpdateStatusAsync(int requestId, UpdateRequestStatusDto dto) =>
        repo.UpdateStatusAsync(requestId, dto);

    public Task DeleteAsync(int requestId, int deletedBy) =>
        repo.DeleteAsync(requestId, deletedBy);

    public Task AutoSaveAsync(int requestId, AutoSaveRequestDto dto) =>
        repo.AutoSaveAsync(requestId, dto);

    public async Task<IEnumerable<RequestDraft>> GetDraftsByProjectAsync(int projectId)
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<RequestDraft>("dbo.usp_Drafts_GetByProject",
            new { ProjectId = projectId },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task UpsertDraftAsync(int requestId, int projectId, int savedBy, string? draftLabel)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_Drafts_Upsert",
            new { RequestId = requestId, ProjectId = projectId, SavedBy = savedBy, DraftLabel = draftLabel },
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
