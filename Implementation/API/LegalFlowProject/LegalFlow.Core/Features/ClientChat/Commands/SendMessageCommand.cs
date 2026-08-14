using MediatR;
using Microsoft.AspNetCore.Http;

namespace LegalFlow.Core.Features.Chat.Commands.SendMessage;

public sealed record SendMessageCommand(
    Guid ReceiverId,
    string? Text,
    List<IFormFile>? Attachments)
    : IRequest<Response<ClientMessageResponse>>;