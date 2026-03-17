using Domain.DTOS.RoomDTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomController(IRoomService _roomService) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Room>> GetAllAsync()
    {
        return await _roomService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _roomService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<int> CreateAsync(RoomCreateDto request)
    {
        return await _roomService.CreateAsync(request);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, RoomUpdateDto request)
    {
        return await _roomService.UpdateAsync(id, request);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _roomService.DeleteAsync(id);
    }
}