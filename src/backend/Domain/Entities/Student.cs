namespace AiLearningPlatform.Domain.Entities;

public class Student
{
    public Guid Id { get; private set; }
    public string KeycloakUserId { get; private set; } = string.Empty;
    public string GitHubUsername { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public Guid CurrentModuleId { get; private set; }
    public StudentLevel Level { get; private set; }
    public string? PersonalityVectorId { get; private set; }
    public string? SkillVectorId { get; private set; }
    public Dictionary<string, object> LearningPreferences { get; private set; } = new();
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Student() { }

    public static Student Create(string keycloakUserId, string gitHubUsername, string email, Guid firstModuleId)
    {
        return new Student
        {
            Id = Guid.NewGuid(),
            KeycloakUserId = keycloakUserId,
            GitHubUsername = gitHubUsername,
            Email = email,
            CurrentModuleId = firstModuleId,
            Level = StudentLevel.Beginner,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
    }

    public void AdvanceLevel()
    {
        Level = Level switch
        {
            StudentLevel.Beginner => StudentLevel.Intermediate,
            StudentLevel.Intermediate => StudentLevel.Advanced,
            _ => Level,
        };
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePersonalityProfile(string vectorId)
    {
        PersonalityVectorId = vectorId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSkillProfile(string vectorId)
    {
        SkillVectorId = vectorId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetModule(Guid moduleId)
    {
        CurrentModuleId = moduleId;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum StudentLevel { Beginner, Intermediate, Advanced }
