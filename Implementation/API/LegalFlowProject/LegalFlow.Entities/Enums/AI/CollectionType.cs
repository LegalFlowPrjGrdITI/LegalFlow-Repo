namespace LegalFlow.Entities.Enums.AI;

public enum CollectionType
{
    Admin,
    Lawyer,
    LawyerAndClient
}
public enum LegalIntentType
{
    Bypass,               // بيانات تعريفية (أسماء، تواريخ، أرقام هوية/قضايا)
    ContractualClause,    // شروط تعاقدية والتزامات (عقود إيجار، عمل، إلخ)
    LitigationAndDefenses,// دفوع وقائع، أسباب اعتراض، مذكرات قانونية
    LegalArticlesAndLaw,  // نصوص مواد، قوانين، سوابق قضائية
    GeneralImprovement    // تحسين صياغة عامة للنصوص الأخرى
}