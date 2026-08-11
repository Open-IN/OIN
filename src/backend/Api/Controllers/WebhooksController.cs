using AiLearningPlatform.Application.AI.Commands;
using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Tasks.Commands;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AiLearningPlatform.Api.Controllers;

[ApiController]
[Route("api/webhooks")]
public class WebhooksController(
    ICommandHandler<ReviewPrCommand, Unit> reviewHandler,
    ICommandHandler<GenerateNextTaskCommand, GenerateTaskResult> nextTaskHandler)
    : ControllerBase
{
    [HttpPost("github")]
    public async Task<IActionResult> GitHubWebhook(CancellationToken ct)
    {
        var eventType = Request.Headers["X-GitHub-Event"].FirstOrDefault();
        using var body = await JsonDocument.ParseAsync(Request.Body, cancellationToken: ct);
        var root = body.RootElement;

        if (eventType == "pull_request")
        {
            var action = root.GetProperty("action").GetString();
            var prNumber = root.GetProperty("pull_request").GetProperty("number").GetInt32();

            if (action == "opened" || action == "synchronize")
            {
                await reviewHandler.HandleAsync(new ReviewPrCommand(prNumber), ct);
                return Ok();
            }

            if (action == "closed" && root.GetProperty("pull_request").GetProperty("merged").GetBoolean())
            {
                var result = await nextTaskHandler.HandleAsync(new GenerateNextTaskCommand(prNumber), ct);
                return Ok(result);
            }
        }

        return Ok();
    }
}
