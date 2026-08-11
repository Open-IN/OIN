using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Students.Commands;
using AiLearningPlatform.Application.Students.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AiLearningPlatform.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController(
    ICommandHandler<RegisterStudentCommand, Guid> registerHandler,
    ICommandHandler<SubmitPersonalityAssessmentCommand, Unit> assessmentHandler,
    ICommandHandler<UploadMaterialCommand, Guid> uploadHandler,
    IQueryHandler<GetStudentProfileQuery, StudentProfileDto?> profileHandler,
    IQueryHandler<GetStudentProgressQuery, StudentProgressDto?> progressHandler)
    : ControllerBase
{
    private string KeycloakUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Missing subject claim.");

    [HttpGet("me")]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var result = await profileHandler.HandleAsync(new GetStudentProfileQuery(KeycloakUserId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("me/progress")]
    public async Task<IActionResult> GetProgress(CancellationToken ct)
    {
        var result = await progressHandler.HandleAsync(new GetStudentProgressQuery(KeycloakUserId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        var id = await registerHandler.HandleAsync(
            new RegisterStudentCommand(KeycloakUserId, req.GitHubUsername, req.Email), ct);
        return Ok(new { studentId = id });
    }

    [HttpPost("me/personality/assess")]
    public async Task<IActionResult> SubmitAssessment([FromBody] AssessmentRequest req, CancellationToken ct)
    {
        await assessmentHandler.HandleAsync(
            new SubmitPersonalityAssessmentCommand(KeycloakUserId, req.AssessmentType, req.RawData), ct);
        return NoContent();
    }

    [HttpPost("me/materials/upload")]
    public async Task<IActionResult> UploadMaterial([FromBody] UploadMaterialRequest req, CancellationToken ct)
    {
        var id = await uploadHandler.HandleAsync(
            new UploadMaterialCommand(KeycloakUserId, req.Title, req.Content, req.ContentType), ct);
        return Ok(new { materialId = id });
    }
}

public record RegisterRequest(string GitHubUsername, string Email);
public record AssessmentRequest(string AssessmentType, Dictionary<string, object> RawData);
public record UploadMaterialRequest(string Title, string Content, string ContentType);
