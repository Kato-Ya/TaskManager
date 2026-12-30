using System.Text.Json;
using NotificationService.Dto;
using StackExchange.Redis;
using NotificationService.Interfaces;

namespace NotificationService.Repositories;
public class RedisNotificationRepository : INotificationRepository
{
    private readonly IDatabase _redisDb;

    public RedisNotificationRepository(IConnectionMultiplexer redis)
    {
        _redisDb = redis.GetDatabase();
    }

    public async Task AddAsync<T>(T notification) where T : INotification
    {
        var redisKey = $"notifications:user:{notification.UserId}";
        var serialized = JsonSerializer.Serialize(notification);
        await _redisDb.ListLeftPushAsync(redisKey, serialized);
    }

    public async Task<IEnumerable<NotificationDto>> GetByUserIdAsync(int userId)
    {
        var redisKey = $"notifications:user:{userId}";
        var items = await _redisDb.ListRangeAsync(redisKey);
        return items
            .Select(i => i.ToString())
            .Where(json => !string.IsNullOrWhiteSpace(json))
            .Select(json => JsonSerializer.Deserialize<NotificationDto>(json))
            .Where(notification => notification is not null)
            .Select(notification => notification!);
    }
}
