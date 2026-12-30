using UserService.Entities;
using UserService.Interfaces;

namespace UserService.Dto;
public class UserDto : IUserData
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    //public string PasswordHash { get; set; } = null!;
    //public DateTime CreatedAt { get; set; }
    public string State { get; set; } = null!;

    //public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    //public ICollection<Roles?> Roles { get; set; } = new List<Roles?>();
}
