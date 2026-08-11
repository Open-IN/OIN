using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;

namespace AiLearningPlatform.Application.Tasks.Commands;

public class GenerateNextTaskCommandHandler(
    ITaskRepository taskRepo,
    IStudentRepository studentRepo,
    IProgressRepository progressRepo,
    IGeminiClient gemini,
    IMcpClient mcp)
    : ICommandHandler<GenerateNextTaskCommand, GenerateTaskResult>
{
    public async Task<GenerateTaskResult> HandleAsync(GenerateNextTaskCommand command, CancellationToken ct = default)
    {
        var completedTask = await taskRepo.GetByGitHubIssueNumberAsync(command.MergedPrNumber, ct)
            ?? throw new InvalidOperationException($"No task found for PR #{command.MergedPrNumber}.");

        completedTask.Complete();
        await taskRepo.UpdateAsync(completedTask, ct);

        var student = await studentRepo.GetByIdAsync(completedTask.StudentId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var progress = await progressRepo.GetByStudentAndModuleAsync(student.Id, student.CurrentModuleId, ct);
        if (progress is not null)
        {
            progress.IncrementCompleted();
            await progressRepo.UpdateAsync(progress, ct);
        }

        await mcp.CloseIssueAsync(command.MergedPrNumber, ct);

        var prompt = $"Generate the next {student.Level} coding task for module {student.CurrentModuleId}. " +
                     $"Return only a concise GitHub issue title (max 80 chars).";

        var title = await gemini.GenerateTaskAsync(prompt, ct);
        var body = $"**Level:** {student.Level}\n**Module:** {student.CurrentModuleId}\n\n" +
                   $"Auto-generated after PR #{command.MergedPrNumber} was merged.";
        var labels = new[] { "ai-generated", student.Level.ToString().ToLower() };

        var issueNumber = await mcp.CreateIssueAsync(title, body, student.GitHubUsername, labels, ct);

        var difficulty = student.Level switch
        {
            StudentLevel.Beginner => TaskDifficulty.Easy,
            StudentLevel.Intermediate => TaskDifficulty.Medium,
            _ => TaskDifficulty.Hard,
        };

        var nextTask = LearningTask.Create(student.Id, issueNumber, title, difficulty);
        await taskRepo.AddAsync(nextTask, ct);

        return new GenerateTaskResult(issueNumber, $"https://github.com/Open-IN/OIN/issues/{issueNumber}");
    }
}
