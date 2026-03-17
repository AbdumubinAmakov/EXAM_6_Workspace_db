using Domain.DTOS.WorkspaceDTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/workspaces")]
public class WorkspaceController(IWorkspaceService _workspaceService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Workspace>> GetAllAsync()
    {
        return await _workspaceService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Workspace?> GetByIdAsync(int id)
    {
        return await _workspaceService.GetByIdAsync(id);
    }

    [HttpGet("room/{roomId:int}")]
    public async Task<IEnumerable<Workspace>> GetByRoomAsync(int roomId)
    {
        return await _workspaceService.GetByRoomAsync(roomId);
    }

    [HttpPost]
    public async Task<int> CreateAsync(CreateWorkspaceRequest request)
    {
        return await _workspaceService.CreateAsync(request);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, UpdateWorkspaceRequest request)
    {
        return await _workspaceService.UpdateAsync(id, request);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _workspaceService.DeleteAsync(id);
    }
}