using NotificationService.GrpcServices;
using NotificationService.Interfaces;
using NotificationService.Repositories;
using NotificationService.Services;

namespace NotificationService;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationServices(this IServiceCollection services)
    {
        //TODO: Verification comment
        //services.AddScoped<INotificationService, Services.NotificationService>();
        services.AddScoped<INotificationRepository, RedisNotificationRepository>();
        services.AddScoped<IEmailSenderService, EmailSenderService>();

        //services.AddScoped(typeof(IRepositoryBase<>), typeof(EfRepositoryTask<>));

        //gRPC
        services.AddScoped<GrpcNotificationServerService>();
        return services;
    }
}
