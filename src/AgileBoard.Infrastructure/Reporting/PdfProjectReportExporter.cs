using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Contracts.Reports;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AgileBoard.Infrastructure.Reporting;

/// <summary>
/// Exportador de reportes a PDF usando QuestPDF (licencia Community). Genera el
/// documento a partir del <see cref="ProjectReportDto"/> compartido.
/// </summary>
public sealed class PdfProjectReportExporter : IProjectReportExporter
{
    static PdfProjectReportExporter()
    {
        // Licencia gratuita para proyectos que cumplen los términos Community.
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public ReportFormat Format => ReportFormat.Pdf;

    public string ContentType => "application/pdf";

    public string FileExtension => "pdf";

    public ReportFile Export(ProjectReportDto report)
    {
        var content = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(text => text.FontSize(10));

                page.Header().Element(header => ComposeHeader(header, report));
                page.Content().Element(body => ComposeContent(body, report));

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();

        var fileName = $"proyecto-{report.ProjectId}-{report.GeneratedAtUtc:yyyyMMdd}.{FileExtension}";
        return new ReportFile(content, ContentType, fileName);
    }

    private static void ComposeHeader(IContainer container, ProjectReportDto report)
    {
        container.Column(column =>
        {
            column.Item().Text("Reporte de proyecto").FontSize(18).SemiBold();
            column.Item().Text(report.ProjectName).FontSize(14).SemiBold();
            column.Item().PaddingTop(2).Text($"Generado: {report.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC").FontSize(9).Light();
        });
    }

    private static void ComposeContent(IContainer container, ProjectReportDto report)
    {
        container.PaddingVertical(10).Column(column =>
        {
            column.Spacing(8);

            column.Item().Column(info =>
            {
                info.Spacing(2);
                info.Item().Text($"Estado: {report.Status}");
                info.Item().Text($"Inicio: {report.StartDate:yyyy-MM-dd}");
                info.Item().Text($"Fin previsto: {(report.ExpectedEndDate.HasValue ? report.ExpectedEndDate.Value.ToString("yyyy-MM-dd") : "-")}");

                if (!string.IsNullOrWhiteSpace(report.Description))
                {
                    info.Item().PaddingTop(4).Text(report.Description!);
                }
            });

            column.Item().PaddingTop(6).Text($"Tareas ({report.Tasks.Count})").FontSize(12).SemiBold();

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                });

                table.Header(header =>
                {
                    HeaderCell(header, "Columna");
                    HeaderCell(header, "Título");
                    HeaderCell(header, "Responsable");
                    HeaderCell(header, "Prioridad");
                    HeaderCell(header, "Creada");
                });

                foreach (var task in report.Tasks)
                {
                    BodyCell(table, task.ColumnName);
                    BodyCell(table, task.Title);
                    BodyCell(table, string.IsNullOrWhiteSpace(task.AssigneeName) ? "Sin asignar" : task.AssigneeName!);
                    BodyCell(table, task.Priority.ToString());
                    BodyCell(table, task.CreatedAt.ToString("yyyy-MM-dd"));
                }
            });
        });
    }

    private static void HeaderCell(TableCellDescriptor descriptor, string text)
    {
        descriptor.Cell()
            .Background(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text)
            .SemiBold();
    }

    private static void BodyCell(TableDescriptor table, string text)
    {
        table.Cell()
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text);
    }
}
