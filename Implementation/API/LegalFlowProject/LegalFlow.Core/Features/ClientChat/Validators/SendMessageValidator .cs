using FluentValidation;

namespace LegalFlow.Core.Features.Chat.Commands.SendMessage;

public sealed class SendMessageCommandValidator
    : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        
    }
}