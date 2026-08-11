namespace AiLearningPlatform.Application.Common.Interfaces;

public interface IMcpClient
{
    Task<int> CreateIssueAsync(string title, string body, string assignee, IEnumerable<string> labels, CancellationToken ct = default);
    Task AddCommentAsync(int issueNumber, string comment, CancellationToken ct = default);
    Task<string> GetPrDiffAsync(int prNumber, CancellationToken ct = default);
    Task UpdateLabelsAsync(int issueNumber, IEnumerable<string> labels, CancellationToken ct = default);
    Task CloseIssueAsync(int issueNumber, CancellationToken ct = default);
}
