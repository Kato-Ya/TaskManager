using NotificationService.Entities;
using NotificationService.Dto;
using NotificationService.Interfaces;

namespace NotificationService.Services;
public class NotificationService : INotificationService
{
    //private readonly NotificationService _notificationService;
    private readonly INotificationRepository _repository;


    public NotificationService(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> SendNotificationAsync(int userId, string message, int taskId)
    {
        var notification = new Notification
        {
            TaskId = taskId,
            UserId = userId,
            Message = message,
            AssignedTime = DateTime.UtcNow,
            IsRead = false
        };

        await _repository.AddAsync(notification);
        return true;
    }

    public async Task<bool> SendMessageNotificationAsync(NotificationMessageDto notificationMessage)
    {
        await _repository.AddAsync(notificationMessage);
        return true;
    }

    public async Task<bool> SendTaskNotificationAsync(NotificationTaskDto notificationTaskDto)
    {
        await _repository.AddAsync(notificationTaskDto);
        return true;
    }

    public async Task<IEnumerable<NotificationDto>> GetNotificationAsync(int userId)
    {
        return await _repository.GetByUserIdAsync(userId);
    }
}
