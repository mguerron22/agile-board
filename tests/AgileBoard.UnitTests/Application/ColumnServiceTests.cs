using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Features.Columns;
using AgileBoard.Domain.Entities;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace AgileBoard.UnitTests.Application;

public sealed class ColumnServiceTests
{
    private readonly IBoardColumnRepository _columns = Substitute.For<IBoardColumnRepository>();
    private readonly IProjectAccessService _access = Substitute.For<IProjectAccessService>();
    private readonly IDateTimeProvider _clock = Substitute.For<IDateTimeProvider>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IBoardRealtimeNotifier _notifier = Substitute.For<IBoardRealtimeNotifier>();

    private ColumnService CreateService() => new(_columns, _access, _clock, _unitOfWork, _notifier);

    [Fact]
    public async Task DeleteAsync_WhenColumnHasTasks_ThrowsConflictException()
    {
        var projectId = Guid.NewGuid();
        var now = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        _clock.UtcNow.Returns(now);

        var column = BoardColumn.Create(projectId, "En progreso", 0, now);
        _columns.GetByProjectOrderedAsync(projectId, Arg.Any<CancellationToken>())
            .Returns(new List<BoardColumn> { column });
        _columns.HasTasksAsync(column.Id, Arg.Any<CancellationToken>())
            .Returns(true);

        var service = CreateService();

        var act = () => service.DeleteAsync(projectId, column.Id, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*no se puede eliminar una columna que contiene tareas*");

        await _unitOfWork.DidNotReceive().BeginTransactionAsync(Arg.Any<System.Data.IsolationLevel>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_WhenColumnDoesNotExist_ThrowsNotFoundException()
    {
        var projectId = Guid.NewGuid();
        _columns.GetByProjectOrderedAsync(projectId, Arg.Any<CancellationToken>())
            .Returns(new List<BoardColumn>());

        var service = CreateService();

        var act = () => service.DeleteAsync(projectId, Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
