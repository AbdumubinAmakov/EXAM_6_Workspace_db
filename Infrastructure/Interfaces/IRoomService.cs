using System;
using Domain.DTOS.RoomDTOs;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IRoomService
{
    Task<IEnumerable<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<int> CreateAsync(RoomCreateDto request);
    Task<bool> UpdateAsync(int id, RoomUpdateDto request);
    Task<bool> DeleteAsync(int id);
}
