namespace LegalFlow.Entities.Models.Docs;

public sealed class DocumentSection : BaseEntity
{
    public string Title { get; private set; } = string.Empty;

    public int Order { get; private set; }

    public Guid DocumentId { get; private set; }
    public Document Document { get; private set; } = null!;

    private readonly List<DocumentField> _fields = [];
    public IReadOnlyCollection<DocumentField> Fields => _fields;

    private DocumentSection() { }

    public DocumentSection(Guid documentId, string title, int order)
    {
        DocumentId = documentId;
        Title = title;
        Order = order;
    }
    public void AddField(DocumentField field)
    {
        _fields.Add(field);
    }
}
public sealed class DocumentField : BaseEntity
{
    public string Label { get; private set; } = string.Empty;

    public int Order { get; private set; }

    public Guid SectionId { get; private set; }
    public DocumentSection Section { get; private set; } = null!;

    private readonly List<DocumentFieldValue> _values = [];
    public IReadOnlyCollection<DocumentFieldValue> Values => _values;

    private DocumentField() { }

    public DocumentField(Guid sectionId, string label, int order)
    {
        SectionId = sectionId;
        Label = label;
        Order = order;
    }
    public void AddValue(DocumentFieldValue value)
    {
        _values.Add(value);
    }
}
public sealed class DocumentFieldValue : BaseEntity
{
    public string Value { get; private set; } = string.Empty;

    public int Order { get; private set; }

    public Guid FieldId { get; private set; }
    public DocumentField Field { get; private set; } = null!;

    private DocumentFieldValue() { }

    public DocumentFieldValue(Guid fieldId, string value, int order)
    {
        FieldId = fieldId;
        Value = value;
        Order = order;
    }
}