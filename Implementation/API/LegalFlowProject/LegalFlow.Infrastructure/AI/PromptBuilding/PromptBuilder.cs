using LegalFlow.Infrastructure.AI.Abstractions;
using LegalFlow.Infrastructure.AI.Results;
using System.Text;

namespace LegalFlow.Infrastructure.AI.PromptBuilding;

public class PromptBuilder : IPromptBuilder
{
    public Task<string> BuildPrompt(string question, IEnumerable<SearchResult> context)
    {
        var sb = new StringBuilder();

        sb.AppendLine("""
            أنت مساعد قانوني مصري متخصص.

            اعتمد فقط على المعلومات الموجودة في قسم Context.

            إذا كانت الإجابة موجودة:
            - أجب اعتمادًا على النص.
            - اذكر المادة إن وجدت.

            إذا لم تكن موجودة:
            - أجب فقط:
            "لا توجد إجابة في المستندات."

            ============================
            Context:
            """);

        foreach (var chunk in context)
        {
            sb.AppendLine("----------------------------------------");
            sb.AppendLine(chunk.Text);
            sb.AppendLine();
        }

        sb.AppendLine("============================");
        sb.AppendLine($"Question: {question}");

        return Task.FromResult(sb.ToString());
    }
}