using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Color = DocumentFormat.OpenXml.Wordprocessing.Color;
using PageSize = DocumentFormat.OpenXml.Wordprocessing.PageSize;

namespace LegalFlow.Infrastructure.AI.Export;

public class ExportDocumentService : IExportDocumentService
{
    private const string ArabicFont = "Noto Sans Arabic";

    public Task<byte[]> ExportPdfAsync(string documentTitle, List<ExportSection> sections)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var pdf = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily(ArabicFont).FontSize(11));

                page.Header()
                    .PaddingBottom(15)
                    .Column(column =>
                    {
                        column.Item()
                            .AlignCenter()
                            .Text(documentTitle)
                            .Bold()
                            .FontSize(20)
                            .FontColor(Colors.Blue.Darken3);

                        column.Item()
                            .PaddingTop(8)
                            .AlignCenter()
                            .Width(60)
                            .Height(3)
                            .Background(Colors.Amber.Medium);
                    });

                page.Content()
                    .PaddingTop(10)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        foreach (var section in sections)
                            column.Item().Element(c => ComposeSection(c, section));
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
            });
        });

        return Task.FromResult(pdf.GeneratePdf());
    }

    private void ComposeSection(IContainer container, ExportSection section)
    {
        container.Background(Colors.Grey.Lighten5).Border(1).BorderColor(Colors.Grey.Lighten2).Column(column =>
        {
            column.Item()
                .Background(Colors.Grey.Lighten4)
                .PaddingVertical(8)
                .PaddingHorizontal(10)
                .AlignRight()
                .Text(section.Title)
                .Bold()
                .FontSize(14)
                .FontColor(Colors.Blue.Darken2);

            foreach (var field in section.Fields)
            {
                column.Item()
                    .BorderBottom(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .PaddingVertical(6)
                    .PaddingHorizontal(10)
                    .Row(row =>
                    {
                        row.RelativeItem(1)
                            .AlignRight()
                            .Text(field.Label)
                            .SemiBold()
                            .FontColor(Colors.Grey.Darken2);

                        row.RelativeItem(2).Column(column =>
                        {
                            if (field.Values == null || field.Values.Count == 0)
                            {
                                column.Item().Text("-").FontColor(Colors.Black);
                                return;
                            }

                            if (field.Values.Count == 1)
                            {
                                column.Item()
                                    .Text(field.Values[0])
                                    .FontColor(Colors.Black);

                                return;
                            }

                            foreach (var value in field.Values)
                            {
                                column.Item().Row(r =>
                                {
                                    r.ConstantItem(12).Text("•");
                                    r.RelativeItem().Text(value);
                                });
                            }
                        });
                    });
            }
        });
    }

    public Task<byte[]> ExportWordAsync(string documentTitle, List<ExportSection> sections)
    {
        using var stream = new MemoryStream();

        using (var document = WordprocessingDocument.Create(
                   stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
            var body = mainPart.Document.AppendChild(new Body());

            // عنوان الملف
            body.Append(CreateTitleParagraph(documentTitle));
            body.Append(new Paragraph()); // سطر فاضي

            foreach (var section in sections)
            {
                body.Append(CreateSectionTitleParagraph(section.Title));
                body.Append(CreateFieldsTable(section.Fields));
                body.Append(new Paragraph()); // مسافة بين السيكشنز
            }

            // خلي الصفحة كلها RTL (اتجاه المستند + المسافات الافتراضية)
            var sectionProps = new SectionProperties(
                new PageSize { Width = 11906, Height = 16838 }, // A4
                new PageMargin { Top = 720, Right = 720, Bottom = 720, Left = 720 },
                new BiDi()
            );
            body.Append(sectionProps);

            mainPart.Document.Save();
        }

        return Task.FromResult(stream.ToArray());
    }

    private static Paragraph CreateTitleParagraph(string text)
    {
        return new Paragraph(
            new ParagraphProperties(
                new Justification { Val = JustificationValues.Center },
                new BiDi()
            ),
            new Run(
                new RunProperties(
                    new Bold(),
                    new FontSize { Val = "36" }, // 18pt
                    new RightToLeftText()
                ),
                new Text(text)
            )
        );
    }

    private static Paragraph CreateSectionTitleParagraph(string text)
    {
        return new Paragraph(
            new ParagraphProperties(
                new Justification { Val = JustificationValues.Right },
                new BiDi(),
                new SpacingBetweenLines { Before = "200", After = "100" }
            ),
            new Run(
                new RunProperties(
                    new Bold(),
                    new FontSize { Val = "28" }, // 14pt
                    new Color { Val = "1F4E79" },
                    new RightToLeftText()
                ),
                new Text(text)
            )
        );
    }

    private static Table CreateFieldsTable(List<ExportField> fields)
    {
        var table = new Table();

        var tableProps = new TableProperties(
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 6, Color = "D9D9D9" },
                new BottomBorder { Val = BorderValues.Single, Size = 6, Color = "D9D9D9" },
                new LeftBorder { Val = BorderValues.Single, Size = 6, Color = "D9D9D9" },
                new RightBorder { Val = BorderValues.Single, Size = 6, Color = "D9D9D9" },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6, Color = "D9D9D9" },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 6, Color = "D9D9D9" }
            ),
            new TableJustification { Val = TableRowAlignmentValues.Center },
            new TableWidth { Type = TableWidthUnitValues.Pct, Width = "5000" },
            new BiDiVisual() // يخلي الجدول نفسه RTL (العمود الأول يبقى على اليمين)
        );
        table.AppendChild(tableProps);

        foreach (var field in fields)
        {
            var row = new TableRow();

            row.Append(CreateCell(field.Label, isLabel: true));
            row.Append(CreateCell(field.Values, false));
            table.Append(row);
        }

        return table;
    }
    private static TableCell CreateCell(List<string> values, bool isLabel)
    {
        var cell = new TableCell();

        cell.Append(new TableCellProperties(
            new TableCellWidth
            {
                Type = TableWidthUnitValues.Pct,
                Width = "2500"
            },
            new Shading
            {
                Val = ShadingPatternValues.Clear,
                Fill = isLabel ? "F2F2F2" : "FFFFFF"
            }
        ));

        if (values == null || values.Count == 0)
        {
            values = ["-"];
        }

        foreach (var value in values)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new Justification
                    {
                        Val = JustificationValues.Right
                    },
                    new BiDi()
                ),
                new Run(
                    new RunProperties(
                        new RightToLeftText()
                    ),
                    new Text(values.Count > 1
                        ? $"• {value}"
                        : value)
                )
            );

            cell.Append(paragraph);
        }

        return cell;
    }
    private static TableCell CreateCell(string text, bool isLabel)
    {
        var cell = new TableCell();

        cell.Append(new TableCellProperties(
            new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "2500" },
            new Shading
            {
                Val = ShadingPatternValues.Clear,
                Fill = isLabel ? "F2F2F2" : "FFFFFF"
            }
        ));

        cell.Append(new Paragraph(
            new ParagraphProperties(
                new Justification { Val = JustificationValues.Right },
                new BiDi()
            ),
            new Run(
                new RunProperties(
                    isLabel ? new Bold() : new Bold { Val = false },
                    new RightToLeftText()
                ),
                new Text(text)
            )
        ));

        return cell;
    }


}
