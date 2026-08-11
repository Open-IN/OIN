using AiLearningPlatform.Application.Apps.Commands;
using AiLearningPlatform.Application.Apps.Queries;
using AiLearningPlatform.Application.Common.CQRS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AiLearningPlatform.Api.Controllers;

[ApiController]
[Route("api/apps")]
[Authorize]
public class AppsController(
    ICommandHandler<GenerateAppCommand, GenerateAppResult> generateHandler,
    ICommandHandler<DeleteAppCommand, Unit> deleteHandler,
    ICommandHandler<IterateAppCommand, IterateAppResult> iterateHandler,
    IQueryHandler<ListAppsQuery, IReadOnlyList<AppDto>> listHandler,
    IQueryHandler<GetAppQuery, AppDto?> getHandler)
    : ControllerBase
{
    private string KeycloakUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Missing subject claim.");

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateAppRequest req, CancellationToken ct)
    {
        var result = await generateHandler.HandleAsync(
            new GenerateAppCommand(KeycloakUserId, req.Prompt, req.AppType), ct);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListApps(CancellationToken ct)
    {
        var apps = await listHandler.HandleAsync(new ListAppsQuery(KeycloakUserId), ct);
        return Ok(apps);
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> GetApp(string name, CancellationToken ct)
    {
        var app = await getHandler.HandleAsync(new GetAppQuery(KeycloakUserId, name), ct);
        return app is null ? NotFound() : Ok(app);
    }

    [HttpPost("{name}/iterate")]
    public async Task<IActionResult> IterateApp(string name, [FromBody] IterateAppRequest req, CancellationToken ct)
    {
        var result = await iterateHandler.HandleAsync(
            new IterateAppCommand(KeycloakUserId, name, req.Prompt), ct);
        return Ok(result);
    }

    [HttpDelete("{name}")]
    public async Task<IActionResult> DeleteApp(string name, CancellationToken ct)
    {
        await deleteHandler.HandleAsync(new DeleteAppCommand(KeycloakUserId, name), ct);
        return NoContent();
    }
}

public record GenerateAppRequest(string Prompt, string AppType);
public record IterateAppRequest(string Prompt);
