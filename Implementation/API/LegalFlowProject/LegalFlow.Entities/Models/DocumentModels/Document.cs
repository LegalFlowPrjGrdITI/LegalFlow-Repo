
using LegalFlow.Entities.Models.CaseModels;
using LegalFlow.Entities.Models.ConsultationModels;

namespace LegalFlow.Entities.Models.DocumentModels;

public class Document : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long Size { get; set; }
    //public string? Version { get; set; }
    public string FilePath { get; set; } = string.Empty;

    public Guid UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = null!;
    public Guid? CaseId { get; set; }
    public Case? Case { get; set; }

    public Guid? SessionId { get; set; }
    public Session? Session { get; set; }

    public Guid? DocumentCategoryId { get; set; }
    public DocumentCategory? DocumentCategory { get; set; }

    // Document M---1 Consultation ("has")
    public Guid? ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }
}
