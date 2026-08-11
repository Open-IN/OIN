namespace AiLearningPlatform.Application.Common.Interfaces;

public record GenerateResult(string AppName, string Url, string Status);

public interface IDeepAgentsClient
{
    Task<GenerateResult> GenerateAsync(string appName, string prompt, string appType, string userId, CancellationToken ct = default);
    Task<GenerateResult> GetStatusAsync(string appName, CancellationToken ct = default);
    Task ScaleAsync(string appName, int replicas, CancellationToken ct = default);
}
