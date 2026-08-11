namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface ILLModel
{
    Task<string> SuggestSectionImprovementAsync(string sectionTitle, string originalText, List<string> context);
    Task<string> SuggestSectionImprovementAsync(
   string sectionTitle,
   string originalText,
   List<string> context,
   string customDirective = "");
}