using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Tasks.Commands;

public record GenerateNextTaskCommand(int MergedPrNumber) : ICommand<GenerateTaskResult>;
