using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Infrastructure.Sidecar;

public class DeepAgentsClient(HttpClient httpClient) : IDeepAgentsClient
{
    public Task<GenerateResult> GenerateAsync(string appName, string prompt, string appType, string userId, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<GenerateResult> GetStatusAsync(string appName, CancellationToken ct = default) => throw new NotImplementedException();
    public Task ScaleAsync(string appName, int replicas, CancellationToken ct = default) => throw new NotImplementedException();
}
