using VanguardFSM.Shared.Enums;
using VanguardFSM.Shared.Models;

namespace VanguardFSM.MaintenanceService.Services;

public interface IDispatchService
{
    Task<IEnumerable<TaskItem>> GetTasksAsync();
    Task<bool> UpdateStatusAsync(int id, ServiceStatus newStatus);
    Task<bool> AssignTaskAsync(int taskId, int workerId);
    Task<bool> AcceptTaskAsync(int taskId);
    Task<IEnumerable<User>> SuggestWorkersAsync(int taskId, double radiusMeters);
    Task<bool> UpdateWorkOrderAsync(int taskId, ServiceUpdateModel update);
}

