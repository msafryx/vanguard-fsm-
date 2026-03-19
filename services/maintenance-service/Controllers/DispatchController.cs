using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VanguardFSM.MaintenanceService.Services;
using VanguardFSM.Shared.Enums;
using VanguardFSM.Shared.Models;

namespace VanguardFSM.MaintenanceService.Controllers;

[ApiController]
[Route("api/dispatch")]
public class DispatchController : ControllerBase
{
    private readonly IDispatchService _dispatch;
    private readonly ILogger<DispatchController> _logger;

    public DispatchController(IDispatchService dispatch, ILogger<DispatchController> logger)
    {
        _dispatch = dispatch;
        _logger = logger;
    }

    [HttpGet("tasks")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        => Ok(await _dispatch.GetTasksAsync());

    [HttpPut("update-status/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ServiceStatus newStatus)
        => await _dispatch.UpdateStatusAsync(id, newStatus) ? NoContent() : NotFound();

    [HttpPost("assign-task/{taskId:int}/{workerId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignTask(int taskId, int workerId)
        => await _dispatch.AssignTaskAsync(taskId, workerId) ? Ok() : NotFound();

    [HttpPost("accept-task/{taskId:int}")]
    [Authorize(Roles = "Worker")]
    public async Task<IActionResult> AcceptTask(int taskId)
        => await _dispatch.AcceptTaskAsync(taskId) ? Ok() : NotFound();

    [HttpGet("suggest-workers/{taskId:int}/{radiusMeters:double}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<User>>> SuggestWorkers(int taskId, double radiusMeters)
        => Ok(await _dispatch.SuggestWorkersAsync(taskId, radiusMeters));

    [HttpPost("update-work/{taskId:int}")]
    [Authorize(Roles = "Worker")]
    public async Task<IActionResult> UpdateWorkOrder(int taskId, [FromBody] ServiceUpdateModel update)
    {
        try
        {
            return await _dispatch.UpdateWorkOrderAsync(taskId, update) ? Ok() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update work order failed");
            return StatusCode(500, "Internal server error");
        }
    }
}

