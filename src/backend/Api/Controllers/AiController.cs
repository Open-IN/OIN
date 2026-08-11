using AiLearningPlatform.Application.AI.Commands;
using AiLearningPlatform.Application.AI.Queries;
using AiLearningPlatform.Application.Common.CQRS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AiLearningPlatform.Api.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController(
    ICommandHandler<ReviewPrCommand, Unit> reviewHandler,
    IQueryHandler<GetHintQuery, string> hintHandler)
    : ControllerBase
{
    private string KeycloakUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Missing subject claim.");

    [HttpPost("review-pr")]
    [AllowAnonymous]
    public async Task<IActionResult> ReviewPr([FromBody] ReviewPrRequest req, CancellationToken ct)
    {
        await reviewHandler.HandleAsync(new ReviewPrCommand(req.PrNumber), ct);
        return NoContent();
    }

    [HttpGet("hint/{taskId:guid}")]
    [Authorize]
    public async Task<IActionResult> GetHint(Guid taskId, CancellationToken ct)
    {
        var hint = await hintHandler.HandleAsync(new GetHintQuery(KeycloakUserId, taskId), ct);
        return Ok(new { hint });
    }
}

public record ReviewPrRequest(int PrNumber);
