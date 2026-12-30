namespace ChatService.Interfaces;
public interface INotificationClientService
{
    Task<bool> SendMessageNotificationAsync(int userId, string message, int messageId);
}
