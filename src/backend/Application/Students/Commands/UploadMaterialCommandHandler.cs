using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Students.Commands;

public class UploadMaterialCommandHandler(
    IStudentRepository studentRepo,
    IVectorStoreService vectorStore)
    : ICommandHandler<UploadMaterialCommand, Guid>
{
    public async Task<Guid> HandleAsync(UploadMaterialCommand command, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var metadata = new Dictionary<string, object>
        {
            ["studentId"] = student.Id.ToString(),
            ["title"] = command.Title,
            ["contentType"] = command.ContentType,
        };

        var vectorId = await vectorStore.UpsertAsync("student-materials", command.Content, metadata, ct);
        return Guid.TryParse(vectorId, out var id) ? id : Guid.NewGuid();
    }
}
