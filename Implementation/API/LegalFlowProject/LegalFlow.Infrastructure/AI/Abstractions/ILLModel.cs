using static LegalFlow.Infrastructure.AI.LLM.LLModel;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface ILLModel
{
    Task<string> SuggestSectionImprovementAsync(string sectionTitle, string originalText, List<string> context);
    #region Immprove Document
    Task<string> SuggestSectionImprovementAsync(
        string sectionTitle,
        string originalText,
        List<string> context,
        string customDirective = "");
    Task<ClassificationResponseDTO> GetStructuredClassificationAsync(string prompt);

    #endregion

    #region Analysis Document
    Task<DocumentAnalysisResultDTO> AnalyzeDocumentFlawsAsync(
        string documentText,
        string lawyerPrompt,
        List<string> context);
    #endregion
}