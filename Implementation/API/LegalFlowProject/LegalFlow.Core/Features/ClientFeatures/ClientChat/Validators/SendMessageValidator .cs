using FluentValidation;
using LegalFlow.Core.Features.ClientFeatures.ClientChat.Commands;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChat.Validators;

public sealed class SendMessageCommandValidator
    : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        
    }
}