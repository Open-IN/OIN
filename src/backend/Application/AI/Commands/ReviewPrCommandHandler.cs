using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.AI.Commands;

public class ReviewPrCommandHandler(IGeminiClient gemini, IMcpClient mcp)
    : ICommandHandler<ReviewPrCommand, Unit>
{
    public async Task<Unit> HandleAsync(ReviewPrCommand command, CancellationToken ct = default)
    {
        var diff = await mcp.GetPrDiffAsync(command.PrNumber, ct);
        var review = await gemini.ReviewPullRequestAsync(command.PrNumber, diff, ct);
        await mcp.AddCommentAsync(command.PrNumber, review, ct);

        return Unit.Value;
    }
}
