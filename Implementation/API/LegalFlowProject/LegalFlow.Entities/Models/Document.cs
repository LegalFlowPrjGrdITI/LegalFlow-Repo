using LegalFlow.Entities.Enums;

namespace LegalFlow.Entities.Models;

public sealed class Document : BaseEntity
{
    #region Properties

    public string FileName { get; private set; } = default!;

    public string FilePath { get; private set; } = default!;

    public string ContentType { get; private set; } = default!;

    public long FileSize { get; private set; }

    public DocumentStatus Status { get; private set; }

    public string? ErrorMessage { get; private set; }

    #endregion

    #region Relations

    public Guid UploadedByUserId { get; private set; }
    public User UploadedByUser { get; private set; } = null!;

    public Guid? CaseId { get; private set; }
    public Case? Case { get; private set; }

    public Guid? SessionId { get; private set; }
    public Session? Session { get; private set; }

    public Guid? ConsultationId { get; private set; }
    public Consultation? Consultation { get; private set; }

    public Guid? DocumentCategoryId { get; private set; }
    public DocumentCategory? DocumentCategory { get; private set; }

    #endregion

    #region Constructors

    private Document()
    {
    }

    public Document(
        string fileName,
        string filePath,
        string contentType,
        long fileSize,
        Guid uploadedByUserId,
        Guid? caseId = null,
        Guid? sessionId = null,
        Guid? consultationId = null,
        Guid? documentCategoryId = null)
    {
        FileName = fileName;
        FilePath = filePath;
        ContentType = contentType;
        FileSize = fileSize;

        UploadedByUserId = uploadedByUserId;
        CaseId = caseId;
        SessionId = sessionId;
        ConsultationId = consultationId;
        DocumentCategoryId = documentCategoryId;

        CreatedAt = DateTime.UtcNow;
        Status = DocumentStatus.Processing;
    }

    #endregion

    #region Domain Methods

    public void MarkProcessing()
    {
        Status = DocumentStatus.Processing;
        ErrorMessage = null;
    }

    public void MarkCompleted()
    {
        Status = DocumentStatus.Completed;
        ErrorMessage = null;
    }

    public void MarkFailed(string errorMessage)
    {
        Status = DocumentStatus.Failed;
        ErrorMessage = errorMessage;
    }

    #endregion
}