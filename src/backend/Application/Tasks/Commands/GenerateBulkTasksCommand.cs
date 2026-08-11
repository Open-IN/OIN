using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Tasks.Commands;

public record GenerateBulkTasksCommand(string ModuleName) : ICommand<int>;
