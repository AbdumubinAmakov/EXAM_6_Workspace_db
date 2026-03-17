using System;
using Domain.DTOS.WorkspaceDTOs;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IWorkspaceService
{
    Task<IEnumerable<Workspace>> GetAllAsync();
    Task<Workspace?> GetByIdAsync(int id);
    Task<IEnumerable<Workspace>> GetByRoomAsync(int roomId);
    Task<int> CreateAsync(CreateWorkspaceRequest request);
    Task<bool> UpdateAsync(int id, UpdateWorkspaceRequest request);
    Task<bool> DeleteAsync(int id);
}
