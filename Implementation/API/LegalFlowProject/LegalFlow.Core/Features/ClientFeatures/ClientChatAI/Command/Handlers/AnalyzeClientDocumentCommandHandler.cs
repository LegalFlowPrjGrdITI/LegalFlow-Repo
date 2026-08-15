using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Handlers;

public class AnalyzeClientDocumentCommandHandler :
    ResponseHandler, IRequestHandler<AnalyzeClientDocumentCommand, ClientChatMessageDto>
{
    private readonly IRepositoryManager _repository;
    //private readonly ILegalAgenticRagService _ragService; // واجهة الـ AI RAG Pipeline

    public AnalyzeClientDocumentCommandHandler(
        IRepositoryManager repository,
        //ILegalAgenticRagService ragService, 
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repository = repository;
        //_ragService = ragService;
    }

    public async Task<ClientChatMessageDto> Handle(AnalyzeClientDocumentCommand request, CancellationToken cancellationToken)
    {
        //var conversation = await _repository.ConversationClientAI
        //    .GetConversationWithMessagesAndFindingsAsync(request.ConversationId);

        //if (conversation == null)
        //    throw new Exception("المحادثة غير موجودة.");

        //// 1. Save Document Locally / Cloud Storage & Vector Embeddings
        //var documentPath = await _ragService.SaveAndEmbedDocumentAsync(request.File, cancellationToken);

        //var document = new ClientDocument(
        //    Guid.NewGuid(),
        //    request.ClientId,
        //    request.File.FileName,
        //    documentPath,
        //    request.File.Length
        //);

        //await _repository.ClientDocument.AddAsync(document);
        //conversation.SetCurrentDocumentMode(document.Id);

        //// 2. Execute Agentic RAG Audit Workflow
        //var auditResult = await _ragService.RunAgenticAuditAsync(documentPath, cancellationToken);

        //// 3. Create AI Analysis Message
        //var aiMessage = new ConversationClientAIMessage(
        //    Guid.NewGuid(),
        //    conversation.Id,
        //    MessageRole.Assistant,
        //    $"تم مسح وتحليل العقد **{request.File.FileName}** بنجاح بواسطة الـ Agentic RAG. إليك نتائج الفحص والمخاطر المكتشفة:",
        //    MessageType.File,
        //    documentPath
        //);

        //// 4. Attach Structured Findings to Message
        //foreach (var finding in auditResult.Findings)
        //{
        //    var entityFinding = new ClientAnalysisFinding(
        //        Guid.NewGuid(),
        //        aiMessage.Id,
        //        finding.ClauseTitle,
        //        finding.IssueDescription,
        //        finding.Recommendation,
        //        finding.RiskLevel
        //    );

        //    aiMessage.AddFinding(entityFinding);
        //}

        //conversation.AddMessage(aiMessage);
        //await _repository.SaveChangesAsync();

        //return new ClientChatMessageDto(
        //    aiMessage.Id,
        //    (int)aiMessage.Role,
        //    (int)aiMessage.Type,
        //    aiMessage.Content,
        //    aiMessage.FilePath,
        //    aiMessage.CreatedAt,
        //    aiMessage.Findings.Select(f => new ClientAnalysisFindingDto(
        //        f.ClauseTitle,
        //        f.IssueDescription,
        //        f.Recommendation,
        //        (int)f.RiskLevel
        //    )).ToList()
        //);

        return null;
    }
}
