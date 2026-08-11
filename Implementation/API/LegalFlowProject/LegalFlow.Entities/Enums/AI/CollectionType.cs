namespace LegalFlow.Entities.Enums.AI;

public enum CollectionType
{
    Admin,
    Lawyer,
    LawyerAndClient
}
public enum AgentActionType
{
    Bypass,          // بيانات بسيطة لا تحتاج RAG
    AnalyzeContract, // تحليل عقد/شرط تعاقدي
    SearchLaws,      // بحث عن نصوص وقوانين في Qdrant
    AnalyzeRequest   // تحليل استفسار قانوني عام
}
