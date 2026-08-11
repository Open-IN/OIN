namespace AiLearningPlatform.Domain.Entities;

public class ProgressRecord
{
    public Guid Id { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid ModuleId { get; private set; }
    public int TasksCompleted { get; private set; }
    public int TotalTasks { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private ProgressRecord() { }

    public static ProgressRecord Create(Guid studentId, Guid moduleId, int totalTasks)
    {
        return new ProgressRecord
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            ModuleId = moduleId,
            TotalTasks = totalTasks,
            TasksCompleted = 0,
            StartedAt = DateTime.UtcNow,
        };
    }

    public void IncrementCompleted()
    {
        TasksCompleted++;
        if (TasksCompleted >= TotalTasks)
            CompletedAt = DateTime.UtcNow;
    }
}
