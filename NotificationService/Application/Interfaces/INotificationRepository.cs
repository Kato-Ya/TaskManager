using NotificationService.Dto;

namespace NotificationService.Interfaces;
public interface INotificationRepository
{
    Task AddAsync<T>(T notification) where T : INotification;
    Task<IEnumerable<NotificationDto>> GetByUserIdAsync(int userId);
}
