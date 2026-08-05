using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Contracts.Reports;
using AgileBoard.Domain.Enums;
using AgileBoard.Infrastructure.Reporting;
using FluentAssertions;
using Xunit;

namespace AgileBoard.UnitTests.Reporting;

public sealed class ReportExporterTests
{
    private static ProjectReportExporterResolver CreateResolver()
        => new(new IProjectReportExporter[]
        {
            new PdfProjectReportExporter(),
            new ExcelProjectReportExporter()
        });

    private static ProjectReportDto SampleReport()
        => new(
            Guid.NewGuid(),
            "Proyecto demo",
            "Descripción del proyecto",
            new DateOnly(2024, 6, 1),
            new DateOnly(2024, 12, 31),
            ProjectStatus.Active,
            new DateTime(2024, 6, 15, 10, 0, 0, DateTimeKind.Utc),
            new List<ProjectReportTaskDto>
            {
                new("Por hacer", "Diseñar API", "Ana", TaskPriority.High, new DateTime(2024, 6, 2, 0, 0, 0, DateTimeKind.Utc)),
                new("En progreso", "Implementar login", null, TaskPriority.Critical, new DateTime(2024, 6, 3, 0, 0, 0, DateTimeKind.Utc))
            });

    [Fact]
    public void Resolve_Pdf_ReturnsPdfExporterWithCorrectMetadata()
    {
        var exporter = CreateResolver().Resolve(ReportFormat.Pdf);

        exporter.Should().BeOfType<PdfProjectReportExporter>();
        exporter.ContentType.Should().Be("application/pdf");
        exporter.FileExtension.Should().Be("pdf");
    }

    [Fact]
    public void Resolve_Excel_ReturnsExcelExporterWithCorrectMetadata()
    {
        var exporter = CreateResolver().Resolve(ReportFormat.Excel);

        exporter.Should().BeOfType<ExcelProjectReportExporter>();
        exporter.ContentType.Should().Be("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        exporter.FileExtension.Should().Be("xlsx");
    }

    [Fact]
    public void PdfExporter_Export_ProducesValidPdfBytes()
    {
        var report = SampleReport();

        var file = new PdfProjectReportExporter().Export(report);

        file.Content.Should().NotBeEmpty();
        file.FileName.Should().StartWith($"proyecto-{report.ProjectId}").And.EndWith(".pdf");
        // La firma de un PDF es "%PDF".
        file.Content.Take(4).Should().Equal((byte)'%', (byte)'P', (byte)'D', (byte)'F');
    }

    [Fact]
    public void ExcelExporter_Export_ProducesValidXlsxBytes()
    {
        var report = SampleReport();

        var file = new ExcelProjectReportExporter().Export(report);

        file.Content.Should().NotBeEmpty();
        file.FileName.Should().StartWith($"proyecto-{report.ProjectId}").And.EndWith(".xlsx");
        // Un .xlsx es un contenedor ZIP: firma "PK".
        file.Content.Take(2).Should().Equal((byte)'P', (byte)'K');
    }
}
