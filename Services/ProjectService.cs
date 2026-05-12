using ConstructAPI.DTOs;
using ConstructAPI.Models;
using ConstructAPI.Repositories.Interfaces;
using ConstructAPI.Services.Interfaces;

namespace ConstructAPI.Services;

public class ProjectService(IProjectRepository repo) : IProjectService
{
    public Task<IEnumerable<Project>> GetAllProjectsAsync() => repo.GetAllAsync();

    public Task<Project?> GetProjectByIdAsync(int projectId) => repo.GetByIdAsync(projectId);

    public Task<int> CreateProjectAsync(CreateProjectDto dto) => repo.InsertAsync(dto);

    public Task UpdateProjectAsync(int projectId, UpdateProjectDto dto) => repo.UpdateAsync(projectId, dto);
}
