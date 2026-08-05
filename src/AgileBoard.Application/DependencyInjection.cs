using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Common.Security;
using AgileBoard.Application.Features.Auth;
using AgileBoard.Application.Features.Board;
using AgileBoard.Application.Features.Columns;
using AgileBoard.Application.Features.Members;
using AgileBoard.Application.Features.Projects;
using AgileBoard.Application.Features.Reports;
using AgileBoard.Application.Features.Tasks;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AgileBoard.Application;

/// <summary>
/// Registro de dependencias de la capa de aplicación: servicios de caso de uso,
/// autorización por proyecto y validadores FluentValidation.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProjectAccessService, ProjectAccessService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<IColumnService, ColumnService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IBoardService, BoardService>();
        services.AddScoped<IReportService, ReportService>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
