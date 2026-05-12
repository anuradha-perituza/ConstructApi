using Dapper;
using Microsoft.Data.SqlClient;
using ConstructAPI.DTOs;
using ConstructAPI.Models;
using ConstructAPI.Repositories.Interfaces;

namespace ConstructAPI.Repositories;

public class RequestRepository(IConfiguration config) : IRequestRepository
{
    private SqlConnection CreateConnection() =>
        new(config.GetConnectionString("ConstructDB"));

    public async Task<IEnumerable<MaterialRequest>> GetByProjectAsync(int projectId, string? status = null)
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<MaterialRequest>("dbo.usp_Requests_GetByProject",
            new { ProjectId = projectId, Status = status },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<MaterialRequest?> GetByIdAsync(int requestId)
    {
        using var conn = CreateConnection();
        using var multi = await conn.QueryMultipleAsync("dbo.usp_Requests_GetById",
            new { RequestId = requestId },
            commandType: System.Data.CommandType.StoredProcedure);

        var request = await multi.ReadFirstOrDefaultAsync<MaterialRequest>();
        if (request is null) return null;

        request.LineItems = (await multi.ReadAsync<RequestLineItem>()).AsList();
        return request;
    }

    public async Task<(int RequestId, string RequestNumber)> InsertAsync(CreateRequestDto dto)
    {
        using var conn = CreateConnection();
        var result = await conn.QueryFirstAsync<dynamic>("dbo.usp_Requests_Insert",
            new
            {
                dto.ProjectId,
                dto.RequestedBy,
                dto.RequiredDate,
                dto.VoiceNoteUrl,
                dto.VoiceLanguage,
                dto.VoiceTranscript,
                dto.AIExtractionJson,
                dto.RequestNotes,
                dto.Status
            },
            commandType: System.Data.CommandType.StoredProcedure);
        return ((int)result.RequestId, (string)result.RequestNumber);
    }

    public async Task UpdateStatusAsync(int requestId, UpdateRequestStatusDto dto)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_Requests_UpdateStatus",
            new
            {
                RequestId = requestId,
                dto.NewStatus,
                dto.ChangedBy,
                dto.Remarks
            },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(int requestId, int deletedBy)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_Requests_Delete",
            new { RequestId = requestId, DeletedBy = deletedBy },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task AutoSaveAsync(int requestId, AutoSaveRequestDto dto)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_Requests_AutoSave",
            new
            {
                RequestId = requestId,
                dto.VoiceNoteUrl,
                dto.VoiceTranscript,
                dto.AIExtractionJson,
                dto.RequestNotes
            },
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
