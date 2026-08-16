using LegalFlow.Core.Common.Behaviors;

public record TestAiCommand
    : IRequest<Response<string>>,
      IAiRequest;