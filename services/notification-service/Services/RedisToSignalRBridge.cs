using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;
using System.Text.Json;
using VanguardFSM.NotificationService.Hubs;

namespace VanguardFSM.NotificationService.Services;

public class RedisToSignalRBridge : BackgroundService
{
    private readonly IConfiguration _config;
    private readonly ILogger<RedisToSignalRBridge> _logger;
    private readonly IHubContext<NotificationHub> _hub;

    public RedisToSignalRBridge(IConfiguration config, ILogger<RedisToSignalRBridge> logger, IHubContext<NotificationHub> hub)
    {
        _config = config;
        _logger = logger;
        _hub = hub;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var redis = _config.GetConnectionString("Redis");
        if (string.IsNullOrWhiteSpace(redis))
        {
            _logger.LogInformation("Redis not configured; event bridge disabled");
            await Task.Delay(Timeout.Infinite, stoppingToken);
            return;
        }

        IConnectionMultiplexer? conn = null;
        try
        {
            conn = await ConnectionMultiplexer.ConnectAsync(redis);
            var sub = conn.GetSubscriber();

            await sub.SubscribeAsync("task.assigned", async (_, message) =>
            {
                try
                {
                    var doc = JsonDocument.Parse((string)message!);
                    await _hub.Clients.All.SendAsync("NewTaskAssigned", doc.RootElement, cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to handle task.assigned");
                }
            });

            await sub.SubscribeAsync("task.completed", async (_, message) =>
            {
                try
                {
                    var doc = JsonDocument.Parse((string)message!);
                    await _hub.Clients.All.SendAsync("TaskCompleted", doc.RootElement, cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to handle task.completed");
                }
            });

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis bridge failed");
        }
        finally
        {
            if (conn is not null)
                await conn.CloseAsync();
        }
    }
}

