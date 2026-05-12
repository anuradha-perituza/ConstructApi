using ConstructAPI.DTOs;
using ConstructAPI.Models;

namespace ConstructAPI.Repositories.Interfaces;

public interface IRequestRepository
{
    Task<IEnumerable<MaterialRequest>> GetByProjectAsync(int projectId, string? status = null);
    Task<MaterialRequest?> GetByIdAsync(int requestId);
    Task<(int RequestId, string RequestNumber)> InsertAsync(CreateRequestDto dto);
    Task UpdateStatusAsync(int requestId, UpdateRequestStatusDto dto);
    Task DeleteAsync(int requestId, int deletedBy);
    Task AutoSaveAsync(int requestId, AutoSaveRequestDto dto);
}
