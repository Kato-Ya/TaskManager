using ChatService.Dto;

namespace ChatService.Interfaces;
public interface IChatMessageSender
{
    Task SendToUserConnectionsAsync(int userId, ChatMessageDto message);
    Task SendToGroupAsync(ChatMessageDto message);
}
