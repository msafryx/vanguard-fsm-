using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using VanguardFSM.MaintenanceService.Data;
using VanguardFSM.Shared.Enums;
using VanguardFSM.Shared.Models;

namespace VanguardFSM.MaintenanceService.Services;

public class DispatchService : IDispatchService
{
    private readonly MaintenanceDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IEventPublisher _events;
    private readonly ILogger<DispatchService> _logger;

    public DispatchService(
        MaintenanceDbContext db,
        IHttpClientFactory httpClientFactory,
        IEventPublisher events,
        ILogger<DispatchService> logger)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _events = events;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskItem>> GetTasksAsync()
        => await _db.Tasks.AsNoTracking().ToListAsync();

    public async Task<bool> UpdateStatusAsync(int id, ServiceStatus newStatus)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return false;

        task.Status = newStatus;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignTaskAsync(int taskId, int workerId)
    {
        var task = await _db.Tasks.FindAsync(taskId);
        if (task is null) return false;

        task.Status = ServiceStatus.Dispatched;
        task.AssignedWorkerId = workerId;
        await _db.SaveChangesAsync();

        await _events.PublishAsync("task.assigned", new { WorkerId = workerId, TaskId = taskId, Title = task.Title });
        return true;
    }

    public async Task<bool> AcceptTaskAsync(int taskId)
    {
        var task = await _db.Tasks.FindAsync(taskId);
        if (task is null) return false;

        task.Status = ServiceStatus.InProgress;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<User>> SuggestWorkersAsync(int taskId, double radiusMeters)
    {
        var task = await _db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == taskId);
        if (task?.Location is null) return Enumerable.Empty<User>();

        try
        {
            var client = _httpClientFactory.CreateClient("user-service");
            var workers = await client.GetFromJsonAsync<List<User>>("api/users/workers/available");
            if (workers is null) return Enumerable.Empty<User>();

            return workers
                .Where(u => u.LastKnownLocation is not null && u.LastKnownLocation.IsWithinDistance(task.Location, radiusMeters))
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to query user-service for workers");
            return Enumerable.Empty<User>();
        }
    }

    public async Task<bool> UpdateWorkOrderAsync(int taskId, ServiceUpdateModel update)
    {
        var task = await _db.Tasks.FindAsync(taskId);
        if (task is null) return false;

        task.Description += $"\n\n--- Work Log ({DateTime.UtcNow:g} UTC) ---\nNotes: {update.Notes}\nParts: {update.PartsUsed}";
        task.Status = ServiceStatus.Completed;

        await _db.SaveChangesAsync();

        await _events.PublishAsync("task.completed", new { TaskId = taskId });
        return true;
    }
}

