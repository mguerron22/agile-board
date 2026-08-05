using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Application.Features.Tasks;
using AgileBoard.Domain.Enums;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace AgileBoard.UnitTests.Application;

public sealed class TaskServiceTests
{
    private readonly IBoardTaskRepository _tasks = Substitute.For<IBoardTaskRepository>();
    private readonly IBoardColumnRepository _columns = Substitute.For<IBoardColumnRepository>();
    private readonly IProjectMemberRepository _members = Substitute.For<IProjectMemberRepository>();
    private readonly IProjectAccessService _access = Substitute.For<IProjectAccessService>();
    private readonly IDateTimeProvider _clock = Substitute.For<IDateTimeProvider>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IBoardRealtimeNotifier _notifier = Substitute.For<IBoardRealtimeNotifier>();

    private TaskService CreateService()
        => new(_tasks, _columns, _members, _access, _clock, _unitOfWork, _notifier);

    [Fact]
    public async Task CreateAsync_WhenAssigneeIsNotProjectMember_ThrowsValidationException()
    {
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();
        var assigneeId = Guid.NewGuid();

        _columns.ExistsInProjectAsync(projectId, columnId, Arg.Any<CancellationToken>()).Returns(true);
        _members.IsMemberAsync(projectId, assigneeId, Arg.Any<CancellationToken>()).Returns(false);

        var request = new CreateTaskRequest
        {
            Title = "Nueva tarea",
            Priority = TaskPriority.Medium,
            BoardColumnId = columnId,
            AssigneeUserId = assigneeId
        };

        var service = CreateService();

        var act = () => service.CreateAsync(projectId, request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*responsable debe ser miembro del proyecto*");

        _tasks.DidNotReceive().Add(Arg.Any<AgileBoard.Domain.Entities.BoardTask>());
    }

    [Fact]
    public async Task CreateAsync_WhenColumnNotInProject_ThrowsValidationException()
    {
        var projectId = Guid.NewGuid();
        var columnId = Guid.NewGuid();

        _columns.ExistsInProjectAsync(projectId, columnId, Arg.Any<CancellationToken>()).Returns(false);

        var request = new CreateTaskRequest
        {
            Title = "Nueva tarea",
            Priority = TaskPriority.Low,
            BoardColumnId = columnId
        };

        var service = CreateService();

        var act = () => service.CreateAsync(projectId, request, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*columna indicada no pertenece al proyecto*");
    }
}
