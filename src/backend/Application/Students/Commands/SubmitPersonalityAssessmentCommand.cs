using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Students.Commands;

public record SubmitPersonalityAssessmentCommand(
    string KeycloakUserId,
    string AssessmentType,
    Dictionary<string, object> RawData)
    : ICommand<Unit>;
