namespace LegalFlow.Infrastructure.IRepository.AI;

public interface IEmbedding
{
    Task<float[]> GetEmbeddingsAsync(string text);
    Task<List<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts);
}
