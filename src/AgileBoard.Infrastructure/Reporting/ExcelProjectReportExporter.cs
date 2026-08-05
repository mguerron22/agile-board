using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Contracts.Reports;
using ClosedXML.Excel;

namespace AgileBoard.Infrastructure.Reporting;

/// <summary>
/// Exportador de reportes a Excel usando ClosedXML. Se eligió ClosedXML por ser una
/// API sencilla y de alto nivel sobre OpenXML (sin dependencias de Office/COM),
/// con soporte directo para filtros automáticos, formatos y ajuste de columnas.
/// </summary>
public sealed class ExcelProjectReportExporter : IProjectReportExporter
{
    public ReportFormat Format => ReportFormat.Excel;

    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public string FileExtension => "xlsx";

    public ReportFile Export(ProjectReportDto report)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Reporte");

        // Datos del proyecto.
        sheet.Cell(1, 1).Value = "Reporte de proyecto";
        sheet.Cell(1, 1).Style.Font.Bold = true;
        sheet.Cell(1, 1).Style.Font.FontSize = 14;

        sheet.Cell(2, 1).Value = "Proyecto";
        sheet.Cell(2, 2).Value = report.ProjectName;
        sheet.Cell(3, 1).Value = "Estado";
        sheet.Cell(3, 2).Value = report.Status.ToString();
        sheet.Cell(4, 1).Value = "Inicio";
        sheet.Cell(4, 2).Value = report.StartDate.ToDateTime(TimeOnly.MinValue);
        sheet.Cell(4, 2).Style.DateFormat.Format = "yyyy-mm-dd";
        sheet.Cell(5, 1).Value = "Fin previsto";
        if (report.ExpectedEndDate.HasValue)
        {
            sheet.Cell(5, 2).Value = report.ExpectedEndDate.Value.ToDateTime(TimeOnly.MinValue);
            sheet.Cell(5, 2).Style.DateFormat.Format = "yyyy-mm-dd";
        }
        else
        {
            sheet.Cell(5, 2).Value = "-";
        }

        sheet.Cell(6, 1).Value = "Generado";
        sheet.Cell(6, 2).Value = report.GeneratedAtUtc;
        sheet.Cell(6, 2).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";

        sheet.Range(2, 1, 6, 1).Style.Font.Bold = true;

        // Tabla de tareas.
        const int headerRow = 8;
        sheet.Cell(headerRow, 1).Value = "Columna";
        sheet.Cell(headerRow, 2).Value = "Título";
        sheet.Cell(headerRow, 3).Value = "Responsable";
        sheet.Cell(headerRow, 4).Value = "Prioridad";
        sheet.Cell(headerRow, 5).Value = "Creada";

        var headerRange = sheet.Range(headerRow, 1, headerRow, 5);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        var currentRow = headerRow + 1;
        foreach (var task in report.Tasks)
        {
            sheet.Cell(currentRow, 1).Value = task.ColumnName;
            sheet.Cell(currentRow, 2).Value = task.Title;
            sheet.Cell(currentRow, 3).Value = string.IsNullOrWhiteSpace(task.AssigneeName) ? "Sin asignar" : task.AssigneeName;
            sheet.Cell(currentRow, 4).Value = task.Priority.ToString();
            sheet.Cell(currentRow, 5).Value = task.CreatedAt;
            sheet.Cell(currentRow, 5).Style.DateFormat.Format = "yyyy-mm-dd";
            currentRow++;
        }

        // Filtros automáticos sobre la cabecera y los datos.
        var lastDataRow = report.Tasks.Count > 0 ? currentRow - 1 : headerRow;
        sheet.Range(headerRow, 1, lastDataRow, 5).SetAutoFilter();

        sheet.Columns(1, 5).AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var content = stream.ToArray();

        var fileName = $"proyecto-{report.ProjectId}-{report.GeneratedAtUtc:yyyyMMdd}.{FileExtension}";
        return new ReportFile(content, ContentType, fileName);
    }
}
