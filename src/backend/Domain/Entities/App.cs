namespace AiLearningPlatform.Domain.Entities;

public class App
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public AppType AppType { get; private set; }
    public AppStatus Status { get; private set; }
    public string? Url { get; private set; }
    public string WorkspacePath { get; private set; } = string.Empty;
    public DateTime? LastActiveAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private App() { }

    public static App Create(Guid userId, string name, string appType)
    {
        return new App
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            AppType = Enum.Parse<AppType>(appType, ignoreCase: true),
            Status = AppStatus.Building,
            WorkspacePath = $"/workspaces/{name}",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
    }

    public void MarkRunning(string url)
    {
        Status = AppStatus.Running;
        Url = url;
        LastActiveAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkIdle()
    {
        Status = AppStatus.Idle;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkFailed()
    {
        Status = AppStatus.Failed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkDeleted()
    {
        Status = AppStatus.Deleted;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum AppType { Sandbox, Project }
public enum AppStatus { Building, Running, Idle, Failed, Deleted }
