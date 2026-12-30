using UserService.Entities;
using UserService.Interfaces;

namespace UserService.Dto;
public class RoleDto : IRoleData
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
