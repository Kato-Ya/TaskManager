using ChatService.ConnectionManager;
using ChatService.Dto;
using ChatService.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ChatService.Services;
public class SignalRChatMessageSender<THub> : IChatMessageSender where THub : Hub
{
    private readonly IHubContext<THub> _hubContext;
    private readonly IConnectionManager _connectionManager;

    public SignalRChatMessageSender(IHubContext<THub> hubContext, IConnectionManager connectionManager)
    {
        _hubContext = hubContext;
        _connectionManager = connectionManager;
    }

    public async Task SendToGroupAsync(ChatMessageDto message)
    {
        await _hubContext.Clients.Group(message.Room!)
            .SendAsync("ReceiveMessage", message);
    }

    public async Task SendToUserConnectionsAsync(int userId, ChatMessageDto message)
    {
        if (!_connectionManager.TryGetConnection(userId, out var connectionIds))
        {
            return;
        }

        foreach (var connectionId in connectionIds.Distinct())
        {
            await _hubContext.Clients.Client(connectionId)
                .SendAsync("ReceiveMessage", message);
        }
    }
}
