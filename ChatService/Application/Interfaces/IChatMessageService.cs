using ChatService.Dto;
using ChatService.Entities;

namespace ChatService.Interfaces;
public interface IChatMessageService
{
    Task<IEnumerable<ChatMessageDto>> GetMessagesByRoomAsync(string room, int take);
    Task<IEnumerable<ChatMessageDto>?> GetConversationMessagesAsync(int? userId, int otherUserId, int take);
    Task<ChatMessageDto?> SendMessageAsync(int? userId, CreateChatMessageDto message);
}