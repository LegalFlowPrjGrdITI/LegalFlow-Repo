using LegalFlow.Entities.Enums.Docs;

namespace LegalFlow.Entities.Models.Docs;

public sealed class Document : BaseEntity
{
    #region Properties
    public string FileName { get; private set; } = default!;
    public string FilePath { get; private set; } = default!;
    public string ContentType { get; private set; } = default!;
    public long FileSize { get; private set; }
    public bool IsConfidential { get; set; } = false;
    public DocumentStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    #endregion

    #region Relations
    public User UploadedByUser { get; private set; } = null!;

    public Guid? CaseId { get; private set; }
    public Case? Case { get; private set; }

    public Guid? SessionId { get; private set; }
    public Session? Session { get; private set; }

    public Guid? ConsultationId { get; private set; }
    public Consultation? Consultation { get; private set; }

    public Guid? DocumentCategoryId { get; private set; }
    public DocumentCategory? DocumentCategory { get; private set; }

    public DocumentSource Source { get; private set; }
    public string? DocumentJson { get; set; } = string.Empty;

    //relation with generator document
    private readonly List<DocumentSection> _sections = [];
    public IReadOnlyCollection<DocumentSection> Sections => _sections;
    #endregion

    #region CTORs

    private Document()
    {
    }
    public Document(
        string fileName, string filePath, string contentType, long fileSize,
        Guid createdByUserId, Guid? caseId = null, Guid? sessionId = null,
        Guid? consultationId = null, Guid? documentCategoryId = null,
        bool isConfidential = false, string? documentJson = "")
    {
        FileName = fileName;
        FilePath = filePath;
        ContentType = contentType;
        FileSize = fileSize;
        CreatedByUserId = createdByUserId;
        CaseId = caseId;
        IsConfidential = isConfidential;
        SessionId = sessionId;
        ConsultationId = consultationId;
        DocumentCategoryId = documentCategoryId;
        Status = DocumentStatus.Processing;
        DocumentJson = documentJson;
    }
    public Document(Guid id,
        string fileName, string filePath, string contentType, long fileSize,
        Guid createdByUserId, Guid? caseId = null, Guid? sessionId = null,
        Guid? consultationId = null, Guid? documentCategoryId = null,
        bool isConfidential = false, string? documentJson = "")
    {
        Id = id;
        FileName = fileName;
        FilePath = filePath;
        ContentType = contentType;
        FileSize = fileSize;
        CreatedByUserId = createdByUserId;
        CaseId = caseId;
        IsConfidential = isConfidential;
        SessionId = sessionId;
        ConsultationId = consultationId;
        DocumentCategoryId = documentCategoryId;
        Status = DocumentStatus.Processing;
        DocumentJson = documentJson;
    }
    #endregion

    #region Helper functions

    public void MarkProcessing() { Status = DocumentStatus.Processing; ErrorMessage = null; }
    public void MarkCompleted() { Status = DocumentStatus.Completed; ErrorMessage = null; }
    public void MarkFailed(string errorMessage) { Status = DocumentStatus.Failed; ErrorMessage = errorMessage; }

    public void UpdateDocument(Guid? documentCategoryId, bool isConfidential)
    {
        DocumentCategoryId = documentCategoryId;
        IsConfidential = isConfidential;
    }

    public void DetachFromSession()
    {
        SessionId = null;
    }

    public void AddSection(DocumentSection section)
    {
        _sections.Add(section);
    }
    #endregion 
}