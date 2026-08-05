using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Common.Security;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace AgileBoard.UnitTests.Application;

public sealed class ProjectAccessServiceTests
{
    private readonly IProjectRepository _projects = Substitute.For<IProjectRepository>();
    private readonly IProjectMemberRepository _members = Substitute.For<IProjectMemberRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();

    private ProjectAccessService CreateService() => new(_projects, _members, _currentUser);

    [Fact]
    public async Task EnsureMemberAsync_WhenUserIsNotMember_ThrowsForbiddenException()
    {
        var projectId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        _currentUser.UserId.Returns(userId);
        _projects.ExistsAsync(projectId, Arg.Any<CancellationToken>()).Returns(true);
        _members.IsMemberAsync(projectId, userId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => CreateService().EnsureMemberAsync(projectId, CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>()
            .WithMessage("*no tiene acceso a este proyecto*");
    }

    [Fact]
    public async Task EnsureMemberAsync_WhenProjectDoesNotExist_ThrowsNotFoundException()
    {
        var projectId = Guid.NewGuid();
        _currentUser.UserId.Returns(Guid.NewGuid());
        _projects.ExistsAsync(projectId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => CreateService().EnsureMemberAsync(projectId, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task EnsureOwnerAsync_WhenUserIsNotOwner_ThrowsForbiddenException()
    {
        var projectId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        _currentUser.UserId.Returns(userId);
        _projects.ExistsAsync(projectId, Arg.Any<CancellationToken>()).Returns(true);
        _members.IsOwnerAsync(projectId, userId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => CreateService().EnsureOwnerAsync(projectId, CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>()
            .WithMessage("*solo el propietario*");
    }

    [Fact]
    public async Task EnsureMemberAsync_WhenUserIsMember_DoesNotThrow()
    {
        var projectId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        _currentUser.UserId.Returns(userId);
        _projects.ExistsAsync(projectId, Arg.Any<CancellationToken>()).Returns(true);
        _members.IsMemberAsync(projectId, userId, Arg.Any<CancellationToken>()).Returns(true);

        var act = () => CreateService().EnsureMemberAsync(projectId, CancellationToken.None);

        await act.Should().NotThrowAsync();
    }
}
