using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;
using System.Text.Json;

namespace AiLearningPlatform.Application.Students.Commands;

public class SubmitPersonalityAssessmentCommandHandler(
    IStudentRepository studentRepo,
    IVectorStoreService vectorStore)
    : ICommandHandler<SubmitPersonalityAssessmentCommand, Unit>
{
    public async Task<Unit> HandleAsync(SubmitPersonalityAssessmentCommand command, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var content = JsonSerializer.Serialize(command.RawData);
        var metadata = new Dictionary<string, object>
        {
            ["studentId"] = student.Id.ToString(),
            ["assessmentType"] = command.AssessmentType,
        };

        var vectorId = await vectorStore.UpsertAsync("personality-assessments", content, metadata, ct);
        student.UpdatePersonalityProfile(vectorId);
        await studentRepo.UpdateAsync(student, ct);

        return Unit.Value;
    }
}
