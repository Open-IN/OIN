using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;

namespace AiLearningPlatform.Application.Students.Commands;

public class RegisterStudentCommandHandler(IStudentRepository studentRepo)
    : ICommandHandler<RegisterStudentCommand, Guid>
{
    public async Task<Guid> HandleAsync(RegisterStudentCommand command, CancellationToken ct = default)
    {
        var existing = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct);
        if (existing is not null)
            return existing.Id;

        var student = Student.Create(command.KeycloakUserId, command.GitHubUsername, command.Email, Guid.Empty);
        await studentRepo.AddAsync(student, ct);
        return student.Id;
    }
}
