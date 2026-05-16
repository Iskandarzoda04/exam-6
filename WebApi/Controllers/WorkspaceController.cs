using Microsoft.AspNetCore.Mvc;
using Infrastructure.Interface;
using Infrastructure.Dtos.Workspace;
using Domain;

namespace WebApi.Controllers;

[ApiController]
[Route("api/workspaces")]
public class WorkspaceController 
{
    private readonly IWorkspaceService _service;

    public WorkspaceController(IWorkspaceService service)
    {
        _service = service;
    }

  
    [HttpGet]
    public async Task<List<Workspace>> GetAll()
    {
        return await _service.GetAllAsync();
    }

  
    [HttpGet("{id}")]
    public async Task<Workspace> GetById(int id)
    {
        return await _service.GetByIdAsync(id);
    }

  
    [HttpPost]
    public async Task<int> Create(CreateWorkspaceDto dto)
    {
        return await _service.CreateAsync(dto);
    }

  
    [HttpPut("{id}")]
    public async Task<int> Update(int id, UpdateWorkspaceDto dto)
    {
        return await _service.UpdateAsync(id, dto);
    }

   
    [HttpDelete("{id}")]
    public async Task<int> Delete(int id)
    {
        return await _service.DeleteAsync(id);
    }
}