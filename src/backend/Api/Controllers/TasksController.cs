using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Tasks.Commands;
using AiLearningPlatform.Application.Tasks.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AiLearningPlatform.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(
    IQueryHandler<GetStudentTasksQuery, IReadOnlyList<TaskDto>> listHandler,
    IQueryHandler<GetTaskQuery, TaskDto?> getHandler,
    ICommandHandler<StartTaskCommand, Unit> startHandler,
    ICommandHandler<GenerateTaskCommand, GenerateTaskResult> generateHandler,
    ICommandHandler<GenerateBulkTasksCommand, int> bulkHandler,
    ICommandHandler<GenerateNextTaskCommand, GenerateTaskResult> nextHandler)
    : ControllerBase
{
    private string KeycloakUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Missing subject claim.");

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> ListMyTasks(CancellationToken ct)
    {
        var tasks = await listHandler.HandleAsync(new GetStudentTasksQuery(KeycloakUserId), ct);
        return Ok(tasks);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetTask(Guid id, CancellationToken ct)
    {
        var task = await getHandler.HandleAsync(new GetTaskQuery(KeycloakUserId, id), ct);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost("{id:guid}/start")]
    [Authorize]
    public async Task<IActionResult> StartTask(Guid id, CancellationToken ct)
    {
        await startHandler.HandleAsync(new StartTaskCommand(KeycloakUserId, id), ct);
        return NoContent();
    }

    [HttpPost("generate")]
    [Authorize(Roles = "maintainer")]
    public async Task<IActionResult> GenerateTask([FromBody] GenerateTaskRequest req, CancellationToken ct)
    {
        var result = await generateHandler.HandleAsync(new GenerateTaskCommand(req.StudentId), ct);
        return Ok(result);
    }

    [HttpPost("generate-bulk")]
    [Authorize(Roles = "maintainer")]
    public async Task<IActionResult> GenerateBulk([FromBody] GenerateBulkRequest req, CancellationToken ct)
    {
        var count = await bulkHandler.HandleAsync(new GenerateBulkTasksCommand(req.ModuleName), ct);
        return Ok(new { tasksCreated = count });
    }

    [HttpPost("generate-next")]
    [AllowAnonymous]
    public async Task<IActionResult> GenerateNext([FromBody] GenerateNextRequest req, CancellationToken ct)
    {
        var result = await nextHandler.HandleAsync(new GenerateNextTaskCommand(req.MergedPrNumber), ct);
        return Ok(result);
    }
}

public record GenerateTaskRequest(Guid StudentId);
public record GenerateBulkRequest(string ModuleName);
public record GenerateNextRequest(int MergedPrNumber);
