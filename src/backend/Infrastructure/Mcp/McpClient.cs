using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Infrastructure.Mcp;

public class McpClient(HttpClient httpClient) : IMcpClient
{
    public Task<int> CreateIssueAsync(string title, string body, string assignee, IEnumerable<string> labels, CancellationToken ct = default) => throw new NotImplementedException();
    public Task AddCommentAsync(int issueNumber, string comment, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<string> GetPrDiffAsync(int prNumber, CancellationToken ct = default) => throw new NotImplementedException();
    public Task UpdateLabelsAsync(int issueNumber, IEnumerable<string> labels, CancellationToken ct = default) => throw new NotImplementedException();
    public Task CloseIssueAsync(int issueNumber, CancellationToken ct = default) => throw new NotImplementedException();
}
