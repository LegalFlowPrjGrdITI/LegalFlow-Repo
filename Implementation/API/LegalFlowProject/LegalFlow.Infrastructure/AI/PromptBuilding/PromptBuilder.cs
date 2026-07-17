
namespace LegalFlow.Infrastructure.AI.PromptBuilding;

public sealed class PromptBuilder : IPromptBuilder
{
    public Task<string> BuildPrompt(string question, IEnumerable<SearchResult> context)
    {
        var sb = new StringBuilder();

        sb.AppendLine("""
                أنت مساعد قانوني مصري متخصص.

                اعتمد فقط على المعلومات الموجودة في قسم "LEGAL CONTEXT".

                التعليمات:

                - أجب باستخدام المعلومات الموجودة فقط.
                - لا تخترع أي معلومة.
                - إذا وُجد رقم مادة قانونية فاذكره.
                - إذا لم تجد الإجابة داخل الـ Context فأجب فقط:

                "لا توجد إجابة في المستندات."

                ========================
                LEGAL CONTEXT
                ========================

                """);

        foreach (var chunk in context)
        {
            sb.AppendLine(chunk.Text);
            sb.AppendLine("--------------------------------");
        }

        sb.AppendLine();

        sb.AppendLine("""
                ========================
                QUESTION
                ========================
                """);

        sb.AppendLine(question);

        sb.AppendLine();

        sb.AppendLine("""
                ========================
                ANSWER
                ========================
                """);

        return Task.FromResult(sb.ToString());
    }
    public Task<string> BuildPrompt(
       IEnumerable<ConversationLawyerAIMessage> history,
      string question,
      IEnumerable<SearchResult> context)
    {
        var sb = new StringBuilder();

        sb.AppendLine("""
            أنت مساعد قانوني مصري متخصص.

            دورك هو الإجابة على السؤال الحالي اعتمادًا على:

            1. سجل المحادثة لفهم سياق الحوار.
            2. المعلومات الموجودة في قسم LEGAL CONTEXT كمصدر وحيد للإجابة.

            التعليمات:

            - استخدم Conversation History لفهم المقصود من السؤال فقط.
            - لا تستخدم Conversation History كمصدر للمعلومات القانونية.
            - اعتمد فقط على LEGAL CONTEXT عند الإجابة.
            - لا تخترع أي معلومة.
            - إذا كانت هناك مادة قانونية فاذكر رقمها.
            - إذا لم تجد الإجابة داخل LEGAL CONTEXT فأجب فقط:

            "لا توجد إجابة في المستندات."

            ========================================
            CONVERSATION HISTORY
            ========================================
            """);

        if (!history.Any())
        {
            sb.AppendLine("لا توجد رسائل سابقة.");
        }
        else
        {
            foreach (var message in history.OrderBy(x => x.CreatedAt))
            {
                var role = message.Role == MessageRole.User
                    ? "User"
                    : "Assistant";

                sb.AppendLine($"{role}: {message.Content}");
            }
        }

        sb.AppendLine();

        sb.AppendLine("""
            ========================================
            LEGAL CONTEXT
            ========================================
            """);

        foreach (var chunk in context)
        {
            sb.AppendLine(chunk.Text);
            sb.AppendLine("----------------------------------------");
        }

        sb.AppendLine();

        sb.AppendLine("""
            ========================================
            CURRENT QUESTION
            ========================================
            """);

        sb.AppendLine(question);

        sb.AppendLine();

        sb.AppendLine("""
            ========================================
            ANSWER
            ========================================
            """);

        return Task.FromResult(sb.ToString());
    }
}