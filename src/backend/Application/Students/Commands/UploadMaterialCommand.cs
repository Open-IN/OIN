using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Students.Commands;

public record UploadMaterialCommand(
    string KeycloakUserId,
    string Title,
    string Content,
    string ContentType)
    : ICommand<Guid>;
