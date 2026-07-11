namespace LegalFlow.Core.Features.AI.Embedding.Commands.Models;

public sealed record CreateOpenAIEmbeddingCommand(string Text)
    : IRequest<float[]>;

