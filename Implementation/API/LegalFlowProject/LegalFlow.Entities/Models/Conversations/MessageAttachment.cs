namespace LegalFlow.Entities.Models.Chat;

public sealed class MessageAttachment : BaseEntity
{
    public Guid MessageId { get; private set; }
    public ClientMessage Message { get; private set; } = null!;

    public string FileName { get; private set; } = string.Empty;

    public string StoredFileName { get; private set; } = string.Empty;

    public string FilePath { get; private set; } = string.Empty;

    public string PublicId { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long FileSize { get; private set; }

    private MessageAttachment()
    {
    }

    public MessageAttachment(
        string fileName,
        string storedFileName,
        string filePath,
        string contentType,
        string publicId,
        long fileSize)
    {
        FileName = fileName;
        StoredFileName = storedFileName;
        FilePath = filePath;
        ContentType = contentType;
        PublicId = publicId;
        FileSize = fileSize;
    }
}