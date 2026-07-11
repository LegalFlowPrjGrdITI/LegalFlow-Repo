using LegalFlow.Core.Features.AI.PromptBuilding.Queries.Models;
using System.Text;

namespace LegalFlow.Core.Features.AI.PromptBuilding.Queries.Handlers;

public class PromptBuilderCommandHandler : ResponseHandler,
    IRequestHandler<PromptBuilderCommand, string>
{
    #region Fileds

    #endregion
    #region Constructors
    public PromptBuilderCommandHandler
        (IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
    }
    #endregion

    #region Handle Functions
    public Task<string> Handle(PromptBuilderCommand request, CancellationToken cancellationToken)
    {
        var sb = new StringBuilder();

        sb.AppendLine("""
                You are a legal assistant.

                Answer ONLY using the provided context.

                If the answer does not exist in the context,
                say:

                "I couldn't find the answer in the provided documents."
                """);

        sb.AppendLine();

        sb.AppendLine("Context:");

        foreach (var chunk in request.Context)
        {
            sb.AppendLine("------------------------");
            sb.AppendLine(chunk.Text);
            sb.AppendLine();
        }

        sb.AppendLine("------------------------");

        sb.AppendLine();

        sb.Append("Question: ");

        sb.AppendLine(request.Question);

        return Task.FromResult(sb.ToString());
    }
    #endregion

}