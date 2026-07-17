namespace LegalFlow.Entities.Models;

public class ExportSection
{
    public string Title { get; set; } = string.Empty;
    public List<ExportField> Fields { get; set; } = new();
}
public class ExportField
{
    public string Label { get; set; } = string.Empty;
    //public string Value { get; set; } = string.Empty;
    public List<string> Values { get; set; } = new List<string>();
}