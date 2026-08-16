namespace LegalFlow.Core.Common.Behaviors;

public interface IMultipleFileUploadRequest
{
    IReadOnlyCollection<long> FileSizesInBytes { get; }
}
