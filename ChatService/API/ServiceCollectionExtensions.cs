using Ardalis.Specification;
using ChatService.ConnectionManager;
using ChatService.Entities;
using ChatService.Hubs;
using ChatService.Services;
using ChatService.Interfaces;
using ChatService.Repositories;

namespace ChatService;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMessageServices(this IServiceCollection services)
    {
        //TODO: Verification comment
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IChatMessageService, ChatMessageService>();
        services.AddScoped<IChatMessageSender, SignalRChatMessageSender<ChatHub>>();
        services.AddSingleton<IConnectionManager, ConnectionManager.ConnectionManager>();
        services.AddScoped<IRoomAccessService, RoomAccessService>();
        services.AddScoped<IChatRoomService, ChatRoomService>();
        //services.AddScoped(IChatService, Services.ChatService);

        services.AddScoped(typeof(IRepositoryBase<>), typeof(EfRepositoryMessage<>));
        services.AddScoped<IRepositoryBase<ChatRoom>, EfRepositoryChatRoom>();

        return services;
    }
}
