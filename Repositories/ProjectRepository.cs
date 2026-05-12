using Dapper;
using Microsoft.Data.SqlClient;
using ConstructAPI.DTOs;
using ConstructAPI.Models;
using ConstructAPI.Repositories.Interfaces;

namespace ConstructAPI.Repositories;

public class ProjectRepository(IConfiguration config) : IProjectRepository
{
    private SqlConnection CreateConnection() =>
        new(config.GetConnectionString("ConstructDB"));

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Project>("dbo.usp_Projects_GetAll",
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<Project?> GetByIdAsync(int projectId)
    {
        using var conn = CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Project>("dbo.usp_Projects_GetById",
            new { ProjectId = projectId },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> InsertAsync(CreateProjectDto dto)
    {
        using var conn = CreateConnection();
        var result = await conn.QueryFirstAsync<dynamic>("dbo.usp_Projects_Insert",
            new
            {
                dto.ProjectCode,
                dto.ProjectName,
                dto.ClientName,
                dto.SiteLocation,
                dto.StartDate,
                dto.EndDate,
                dto.CreatedBy
            },
            commandType: System.Data.CommandType.StoredProcedure);
        return (int)result.ProjectId;
    }

    public async Task UpdateAsync(int projectId, UpdateProjectDto dto)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_Projects_Update",
            new
            {
                ProjectId = projectId,
                dto.ProjectName,
                dto.ClientName,
                dto.SiteLocation,
                dto.StartDate,
                dto.EndDate,
                dto.Status
            },
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
