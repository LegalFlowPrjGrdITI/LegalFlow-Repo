using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Entities.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LegalFlow.Infrastructure.AI.Export
{
    public class ExportDocumentService : IExportDocumentService
    {
        public Task<byte[]> ExportPdfAsync(List<ExportSection> sections)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var pdf = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Content().Column(column =>
                    {
                        foreach (var section in sections)
                        {
                            column.Item().Text(section.Key)
                                .Bold()
                                .FontSize(18);

                            column.Item().PaddingBottom(5);

                            column.Item().Text(section.Body);

                            column.Item().PaddingBottom(20);
                        }
                    });
                });
            });

            return Task.FromResult(pdf.GeneratePdf());
        }

        public Task<byte[]> ExportWordAsync(List<ExportSection> sections)
        {
            using var stream = new MemoryStream();

            using (var document =
                   WordprocessingDocument.Create(
                        stream,
                        WordprocessingDocumentType.Document,
                        true))
            {
                var mainPart = document.AddMainDocumentPart();

                var body = new Body();

                foreach (var section in sections)
                {
                    body.Append(

                        new Paragraph(
                            new Run(
                                new Text(section.Key)
                            )
                        ),

                        new Paragraph(
                            new Run(
                                new Text(section.Body)
                            )
                        ),

                        new Paragraph()

                    );
                }

                mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(body);

                mainPart.Document.Save();
            }

            return Task.FromResult(stream.ToArray());
        }
    }
} 