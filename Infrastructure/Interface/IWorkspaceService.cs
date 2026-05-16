using Domain;
using Infrastructure.Dtos.Workspace;

namespace Infrastructure.Interface;

public interface IWorkspaceService
{
     Task<List<Workspace>> GetAllAsync();
    Task<Workspace> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateWorkspaceDto createWorkspaceDto);
    Task<int> UpdateAsync(int id, UpdateWorkspaceDto updateWorkspaceDto);
    Task<int> DeleteAsync(int id);
}
