using AgileBoard.Application.Contracts.Reports;

namespace AgileBoard.Application.Abstractions.Reporting;

/// <summary>
/// Estrategia de exportación de reportes. Cada implementación declara su formato,
/// content-type y extensión, y sabe generar el archivo a partir del DTO común.
/// Agregar un nuevo formato = agregar una implementación (Open/Closed).
/// </summary>
public interface IProjectReportExporter
{
    ReportFormat Format { get; }

    string ContentType { get; }

    string FileExtension { get; }

    ReportFile Export(ProjectReportDto report);
}
