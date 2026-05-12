using ConstructAPI.DTOs;
using ConstructAPI.Models;

namespace ConstructAPI.Services.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<Project?> GetProjectByIdAsync(int projectId);
    Task<int> CreateProjectAsync(CreateProjectDto dto);
    Task UpdateProjectAsync(int projectId, UpdateProjectDto dto);
}
