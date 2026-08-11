namespace AiLearningPlatform.Domain.Entities;

public class Module
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int Order { get; private set; }
    public List<Guid> Prerequisites { get; private set; } = new();
}
