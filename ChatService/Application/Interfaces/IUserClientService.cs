using ChatService.Dto;

namespace ChatService.Interfaces;
public interface IUserClientService
{
    Task<UserDto?> GetUserByIdAsync(int userId);
}
