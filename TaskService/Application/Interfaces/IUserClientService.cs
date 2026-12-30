using TaskService.Dto;

namespace TaskService.Interfaces;
public interface IUserClientService
{
    Task<UserDto?> GetUserByIdAsync(int userId);
}
