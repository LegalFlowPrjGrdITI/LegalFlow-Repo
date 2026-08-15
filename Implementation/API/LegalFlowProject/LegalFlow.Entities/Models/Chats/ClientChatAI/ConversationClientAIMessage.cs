using LegalFlow.Entities.Enums.Chats;
using LegalFlow.Entities.Enums.Conversations;

namespace LegalFlow.Entities.Models.Chats.ClientChatAI;

public sealed class ConversationClientAIMessage : BaseEntity
{
    private readonly List<ClientAnalysisFinding> _findings = [];

    private ConversationClientAIMessage()
    {
    }

    public ConversationClientAIMessage(
        Guid id,
        Guid conversationClientAIId,
        MessageRole role,
        string content,
        MessageType messageType,
        string? filePath = null)
    {
        Id = id;
        ConversationClientAIId = conversationClientAIId;
        Role = role;
        Content = content;
        Type = messageType;
        FilePath = filePath;
    }

    public Guid ConversationClientAIId { get; private set; }
    public ConversationClientAI ConversationClientAI { get; private set; } = null!;

    public MessageRole Role { get; private set; }
    public MessageType Type { get; private set; } // Text, Image, File, Voice, System
    public string Content { get; private set; } = string.Empty;
    public string? FilePath { get; private set; }

    // RAG Agent Structured Audit Findings
    public IReadOnlyCollection<ClientAnalysisFinding> Findings => _findings;

    public void AddFinding(ClientAnalysisFinding finding)
    {
        _findings.Add(finding);
    }
}

public sealed class ClientDocument : BaseEntity
{
    private ClientDocument()
    {
    }

    public ClientDocument(Guid id, Guid clientId, string fileName, string filePath, long fileSizeBytes)
    {
        Id = id;
        ClientId = clientId;
        FileName = fileName;
        FilePath = filePath;
        FileSizeBytes = fileSizeBytes;
        UploadedAt = DateTime.UtcNow;
    }

    public Guid ClientId { get; private set; }
    public Client Client { get; private set; } = null!;

    public string FileName { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;
    public long FileSizeBytes { get; private set; }
    public DateTime UploadedAt { get; private set; }

    // Vector DB External Reference Key (لو بتخزن الـ Embeddings في Vector DB زي Qdrant / Pinecone /pgvector)
    public string? VectorCollectionId { get; set; }
}

public sealed class ClientAnalysisFinding : BaseEntity
{
    private ClientAnalysisFinding()
    {
    }

    public ClientAnalysisFinding(
        Guid id,
        Guid messageId,
        string clauseTitle,
        string issueDescription,
        string recommendation,
        RiskLevel riskLevel)
    {
        Id = id;
        ConversationClientAIMessageId = messageId;
        ClauseTitle = clauseTitle;
        IssueDescription = issueDescription;
        Recommendation = recommendation;
        RiskLevel = riskLevel;
    }

    public Guid ConversationClientAIMessageId { get; private set; }
    public ConversationClientAIMessage Message { get; private set; } = null!;

    public string ClauseTitle { get; private set; } = string.Empty;       // اسم/عنوان البند (مثال: البند 8 - الشرط الجزائي)
    public string IssueDescription { get; private set; } = string.Empty;  // شرح المشكلة أو الثغرة القانونية
    public string Recommendation { get; private set; } = string.Empty;    // التوصية والصياغة البديلة المقترحة
    public RiskLevel RiskLevel { get; private set; }                      // مستوى الخطورة (Low, Medium, High)
}

public enum RiskLevel
{
    Low = 1,
    Medium = 2,
    High = 3
}
public sealed class ConversationClientAI : BaseEntity
{
    private readonly List<ConversationClientAIMessage> _messages = [];

    private ConversationClientAI()
    {
    }

    public ConversationClientAI(Guid clientId, string title, ConversationMode conversationMode = ConversationMode.Global)
    {
        ClientId = clientId;
        Title = title;
        ConversationMode = conversationMode;
    }

    public Guid ClientId { get; private set; }
    public Client Client { get; private set; } = null!;

    public string Title { get; set; } = string.Empty;
    public ConversationMode ConversationMode { get; set; } = ConversationMode.Global;

    // Optional references based on ConversationMode
    public Guid? CurrentDocumentId { get; private set; }
    public ClientDocument? CurrentDocument { get; private set; }

    public Guid? CaseId { get; private set; }

    public IReadOnlyCollection<ConversationClientAIMessage> Messages => _messages;

    public void SetCurrentDocumentMode(Guid documentId)
    {
        CurrentDocumentId = documentId;
        ConversationMode = ConversationMode.CurrentDocument;
    }

    public void SetCaseMode(Guid caseId)
    {
        CaseId = caseId;
        ConversationMode = ConversationMode.Case;
    }

    public void AddMessage(ConversationClientAIMessage message)
    {
        _messages.Add(message);
    }
}