using ConstructAPI.DTOs;
using ConstructAPI.Models;

namespace ConstructAPI.Repositories.Interfaces;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(int projectId);
    Task<int> InsertAsync(CreateProjectDto dto);
    Task UpdateAsync(int projectId, UpdateProjectDto dto);
}
