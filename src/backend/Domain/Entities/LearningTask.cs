namespace AiLearningPlatform.Domain.Entities;

public class LearningTask
{
    public Guid Id { get; private set; }
    public Guid StudentId { get; private set; }
    public int GitHubIssueNumber { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public TaskStatus Status { get; private set; }
    public TaskDifficulty Difficulty { get; private set; }
    public DateTime AssignedAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private LearningTask() { }

    public static LearningTask Create(Guid studentId, int gitHubIssueNumber, string title, TaskDifficulty difficulty)
    {
        return new LearningTask
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            GitHubIssueNumber = gitHubIssueNumber,
            Title = title,
            Difficulty = difficulty,
            Status = TaskStatus.Assigned,
            AssignedAt = DateTime.UtcNow,
        };
    }

    public void Start()
    {
        if (Status != TaskStatus.Assigned)
            throw new InvalidOperationException("Only assigned tasks can be started.");
        Status = TaskStatus.InProgress;
        StartedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != TaskStatus.InProgress)
            throw new InvalidOperationException("Only in-progress tasks can be completed.");
        Status = TaskStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }
}

public enum TaskStatus { Assigned, InProgress, Completed }
public enum TaskDifficulty { Easy, Medium, Hard }
