namespace LegalFlow.Entities.Helpers;

public class DocumentJson
{
    public string Title { get; set; } = string.Empty;
    public List<DocumentSectionJson> Sections { get; set; } = [];
}

public class DocumentSectionJson
{
    public string Title { get; set; } = string.Empty;
    public List<DocumentFieldJson> Fields { get; set; } = [];
}

public class DocumentFieldJson
{
    public string Label { get; set; } = string.Empty;
    public List<string> Values { get; set; } = [];
}