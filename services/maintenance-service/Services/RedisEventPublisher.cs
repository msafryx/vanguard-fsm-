using StackExchange.Redis;
using System.Text.Json;

namespace VanguardFSM.MaintenanceService.Services;

public class RedisEventPublisher : IEventPublisher
{
    private readonly ILogger<RedisEventPublisher> _logger;
    private readonly Lazy<Task<IConnectionMultiplexer?>> _conn;

    public RedisEventPublisher(IConfiguration config, ILogger<RedisEventPublisher> logger)
    {
        _logger = logger;
        var redis = config.GetConnectionString("Redis");

        _conn = new Lazy<Task<IConnectionMultiplexer?>>(async () =>
        {
            if (string.IsNullOrWhiteSpace(redis))
                return null;

            try
            {
                return await ConnectionMultiplexer.ConnectAsync(redis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis connect failed");
                return null;
            }
        });
    }

    public async Task PublishAsync(string topic, object payload, CancellationToken ct = default)
    {
        var conn = await _conn.Value;
        if (conn is null) return;

        try
        {
            var db = conn.GetSubscriber();
            await db.PublishAsync(topic, JsonSerializer.Serialize(payload));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis publish failed for topic {Topic}", topic);
        }
    }
}

