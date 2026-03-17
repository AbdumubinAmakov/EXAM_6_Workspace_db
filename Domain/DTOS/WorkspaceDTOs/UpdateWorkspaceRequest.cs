using System;

namespace Domain.DTOS.WorkspaceDTOs;

public class UpdateWorkspaceRequest
{
    public int RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
