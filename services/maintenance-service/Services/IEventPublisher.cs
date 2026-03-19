namespace VanguardFSM.MaintenanceService.Services;

public interface IEventPublisher
{
    Task PublishAsync(string topic, object payload, CancellationToken ct = default);
}

