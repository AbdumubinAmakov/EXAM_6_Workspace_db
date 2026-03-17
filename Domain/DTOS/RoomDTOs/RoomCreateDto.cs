using System;

namespace Domain.DTOS.RoomDTOs;

public class RoomCreateDto
{
    public required string Name { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerHour { get; set; }
}
