using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Infrastructure.AI;

public class GeminiClient(HttpClient httpClient) : IGeminiClient
{
    public Task<string> GenerateTaskAsync(string prompt, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<string> ReviewPullRequestAsync(int prNumber, string diff, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<string> GetHintAsync(string taskDescription, CancellationToken ct = default) => throw new NotImplementedException();
}
