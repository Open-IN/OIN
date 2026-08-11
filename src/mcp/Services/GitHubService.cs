namespace McpServer.Services;

public interface IGitHubService
{
    Task<int> CreateIssueAsync(string title, string body, string assignee, IEnumerable<string> labels, CancellationToken ct = default);
    Task AddCommentAsync(int issueNumber, string comment, CancellationToken ct = default);
    Task<string> GetPrDiffAsync(int prNumber, CancellationToken ct = default);
    Task UpdateLabelsAsync(int issueNumber, IEnumerable<string> labels, CancellationToken ct = default);
    Task CloseIssueAsync(int issueNumber, CancellationToken ct = default);
}

public class GitHubService : IGitHubService
{
    // Octokit.NET client injected via constructor — token held in env only, never passed to AI
    public Task<int> CreateIssueAsync(string title, string body, string assignee, IEnumerable<string> labels, CancellationToken ct = default) => throw new NotImplementedException();
    public Task AddCommentAsync(int issueNumber, string comment, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<string> GetPrDiffAsync(int prNumber, CancellationToken ct = default) => throw new NotImplementedException();
    public Task UpdateLabelsAsync(int issueNumber, IEnumerable<string> labels, CancellationToken ct = default) => throw new NotImplementedException();
    public Task CloseIssueAsync(int issueNumber, CancellationToken ct = default) => throw new NotImplementedException();
}
