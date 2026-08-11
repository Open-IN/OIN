namespace AiLearningPlatform.Application.Common.Interfaces;

public interface IGeminiClient
{
    Task<string> GenerateTaskAsync(string prompt, CancellationToken ct = default);
    Task<string> ReviewPullRequestAsync(int prNumber, string diff, CancellationToken ct = default);
    Task<string> GetHintAsync(string taskDescription, CancellationToken ct = default);
}
