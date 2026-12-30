using System.Collections.Concurrent;
using System.Security.Claims;
using ChatService.Dto;
using ChatService.Entities;
using ChatService.Exceptions;
using ChatService.Interfaces;
using System.Threading.Tasks;

namespace ChatService.Services;
public class ChatService : IChatService
{
    private readonly IMessageService _messageService;
    private readonly IUserClientService _grpcUserClient;
    private readonly INotificationClientService _grpcNotificationClient;
    private readonly IChatMessageSender _chatMessageSender;
    private readonly IRoomAccessService _roomAccessService;


    public ChatService(
        IMessageService messageService,
        IUserClientService grpcUserClient,
        INotificationClientService grpcNotificationClient,
        IChatMessageSender chatMessageSender,
        IRoomAccessService roomAccessService)
    {
        _messageService = messageService;
        _grpcUserClient = grpcUserClient;
        _grpcNotificationClient = grpcNotificationClient;
        _chatMessageSender = chatMessageSender;
        _roomAccessService = roomAccessService;
    }

    public async Task<ChatMessageDto> SendMessageAsync(CreateChatMessageDto createChatMessageDto)
    {
        var roomName = createChatMessageDto.Room ?? "global";

        if (!createChatMessageDto.ReceiverId.HasValue)
        {
            var hasAccess = await _roomAccessService.CanAccessRoomAsync(roomName, createChatMessageDto.SenderId);
            if (!hasAccess)
            {
                throw new RoomAccessDeniedException(
                    $"Access to room '{roomName}' is denied for user {createChatMessageDto.SenderId}.");
            }
        }

        var user = await _grpcUserClient.GetUserByIdAsync(createChatMessageDto.SenderId);
        if (user == null)
        {
            throw new ChatUserNotFoundException($"User with id {createChatMessageDto.SenderId} not found");
        }

        var message = new ChatMessage
        {
            Room = createChatMessageDto.Room ?? "global",
            SenderId = createChatMessageDto.SenderId,
            SenderName = user.Username,
            ReceiverId = createChatMessageDto.ReceiverId,
            Text = createChatMessageDto.Text,
            SentAt = DateTime.UtcNow
        };

        var savedMessage = await _messageService.SaveMessageAsync(message);

        var chatMessageDtoResult = new ChatMessageDto
        {
            Id = savedMessage.Id,
            Room = savedMessage.Room,
            SenderId = savedMessage.SenderId,
            SenderName = savedMessage.SenderName,
            ReceiverId = savedMessage.ReceiverId,
            Text = savedMessage.Text,
            SentAt = savedMessage.SentAt
        };

            //await _hubContext.Clients.Group(chatMessageDtoResult.Room!).SendAsync("ReceiveMessage", chatMessageDtoResult);

            //if (savedMessage.ReceiverId.HasValue)
            //{

            //    await _grpcNotificationClient.SendMessageNotificationAsync(
            //        savedMessage.ReceiverId.Value,  
            //        $"Вам пришло сообщение: {savedMessage.Text}",
            //        savedMessage.Id
            //    );
            //}

            if (savedMessage.ReceiverId.HasValue)
        {
            // personal messages
            await _chatMessageSender.SendToUserConnectionsAsync(savedMessage.SenderId, chatMessageDtoResult);
            if (savedMessage.ReceiverId.Value != savedMessage.SenderId)
            {
                await _chatMessageSender.SendToUserConnectionsAsync(savedMessage.ReceiverId.Value, chatMessageDtoResult);
            }

            await _grpcNotificationClient.SendMessageNotificationAsync(
                savedMessage.ReceiverId.Value,
                $"You have received a message: {savedMessage.Text}",
                savedMessage.Id
            );
        }
        else
        {
            // group's messages
            await _chatMessageSender.SendToGroupAsync(chatMessageDtoResult);
        }


        return chatMessageDtoResult;
    }
}
