namespace TaskService.Interfaces;
public interface INotificationClientService
{
    Task<bool> SendTaskNotificationAsync(int userId, string message, int taskId);
}
