using Dapper;
using Microsoft.Data.SqlClient;
using ConstructAPI.DTOs;
using ConstructAPI.Models;
using ConstructAPI.Repositories.Interfaces;

namespace ConstructAPI.Repositories;

public class MaterialRepository(IConfiguration config) : IMaterialRepository
{
    private SqlConnection CreateConnection() =>
        new(config.GetConnectionString("ConstructDB"));

    public async Task<IEnumerable<Material>> GetAllAsync(int? categoryId = null)
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Material>("dbo.usp_Materials_GetAll",
            new { CategoryId = categoryId },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<Material>> SearchAsync(string searchTerm)
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Material>("dbo.usp_Materials_Search",
            new { SearchTerm = searchTerm },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> InsertAsync(CreateLineItemDto dto)
    {
        using var conn = CreateConnection();
        var result = await conn.QueryFirstAsync<dynamic>("dbo.usp_LineItems_Insert",
            new
            {
                dto.RequestId,
                dto.MaterialId,
                dto.ItemDescription,
                dto.Quantity,
                dto.Unit,
                dto.UnitPrice,
                dto.AIConfidence,
                dto.IsAIExtracted,
                dto.IsManuallyAdded,
                dto.Notes
            },
            commandType: System.Data.CommandType.StoredProcedure);
        return (int)result.LineItemId;
    }

    public async Task UpdateLineItemAsync(int lineItemId, UpdateLineItemDto dto)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_LineItems_Update",
            new
            {
                LineItemId = lineItemId,
                dto.MaterialId,
                dto.ItemDescription,
                dto.Quantity,
                dto.Unit,
                dto.UnitPrice,
                dto.Notes
            },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task DeleteLineItemAsync(int lineItemId)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_LineItems_Delete",
            new { LineItemId = lineItemId },
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task BulkInsertLineItemsAsync(BulkInsertLineItemsDto dto)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync("dbo.usp_LineItems_BulkInsert",
            new { dto.RequestId, dto.ItemsJson },
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
