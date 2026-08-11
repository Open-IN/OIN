using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.AI.Commands;

public record ReviewPrCommand(int PrNumber) : ICommand<Unit>;
