using ConstructAPI.DTOs;
using ConstructAPI.Models;

namespace ConstructAPI.Repositories.Interfaces;

public interface IMaterialRepository
{
    Task<IEnumerable<Material>> GetAllAsync(int? categoryId = null);
    Task<IEnumerable<Material>> SearchAsync(string searchTerm);
    Task<int> InsertAsync(CreateLineItemDto dto);
    Task UpdateLineItemAsync(int lineItemId, UpdateLineItemDto dto);
    Task DeleteLineItemAsync(int lineItemId);
    Task BulkInsertLineItemsAsync(BulkInsertLineItemsDto dto);
}
