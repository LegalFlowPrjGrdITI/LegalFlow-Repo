namespace LegalFlow.Infrastructure.AI.Results;

//public class IndexChunksDTO
//{
//    public string FileName { get; set; }
//    public string PathFile { get; set; }
//    public string DocumentId { get; set; }
//    public string CategroyId { get; set; }
//    public string? CollectionName { get; set; } = string.Empty;
//    public List<string> Chunks { get; set; }
//    public List<float[]> Vectors { get; set; }
//}

public sealed class IndexChunksDTO
{
    public required string CollectionName { get; init; }

    public required string FileName { get; init; }

    public required string PathFile { get; init; }

    public required Guid DocumentId { get; init; }

    public Guid? CategoryId { get; init; }

    public string? Category { get; init; }

    public Guid? LawyerId { get; init; }

    public Guid? CaseId { get; init; }

    public Guid? ConsultationId { get; init; }

    public required List<string> Chunks { get; init; }

    public required List<float[]> Vectors { get; init; }
}