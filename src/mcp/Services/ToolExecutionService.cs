namespace McpServer.Services;

public interface IToolExecutionService
{
    Task<object> ExecuteAsync(string toolName, Dictionary<string, object> parameters, CancellationToken ct = default);
}

public class ToolExecutionService(IGitHubService gitHub) : IToolExecutionService
{
    public Task<object> ExecuteAsync(string toolName, Dictionary<string, object> parameters, CancellationToken ct = default) => throw new NotImplementedException();
}
