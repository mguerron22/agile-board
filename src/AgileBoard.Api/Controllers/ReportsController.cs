using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Common.Filtering;
using AgileBoard.Application.Features.Reports;
using AgileBoard.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Genera el reporte del proyecto en PDF. Admite los filtros opcionales de tareas.</summary>
    [HttpGet("pdf")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPdf(
        Guid projectId,
        [FromQuery] Guid? assigneeUserId,
        [FromQuery] TaskPriority? priority,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var filter = new TaskFilter(assigneeUserId, priority, search);
        var report = await _reportService.GenerateAsync(projectId, ReportFormat.Pdf, filter, cancellationToken);
        return File(report.Content, report.ContentType, report.FileName);
    }

    /// <summary>Genera el reporte del proyecto en Excel. Admite los filtros opcionales de tareas.</summary>
    [HttpGet("excel")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetExcel(
        Guid projectId,
        [FromQuery] Guid? assigneeUserId,
        [FromQuery] TaskPriority? priority,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var filter = new TaskFilter(assigneeUserId, priority, search);
        var report = await _reportService.GenerateAsync(projectId, ReportFormat.Excel, filter, cancellationToken);
        return File(report.Content, report.ContentType, report.FileName);
    }
}
