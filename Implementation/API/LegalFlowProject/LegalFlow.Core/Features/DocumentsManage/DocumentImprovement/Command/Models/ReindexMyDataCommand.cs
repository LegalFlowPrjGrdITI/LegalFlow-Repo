namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;

/// <summary>
/// يعيد فهرسة كل قضايا ومستندات المحامي الحالي في محرك البحث الذكي.
/// بيتنادى مرة واحدة للبيانات القديمة اللي اتعملت قبل ما الفهرسة التلقائية تشتغل.
/// </summary>
public record ReindexMyDataCommand : IRequest<Response<string>>;
