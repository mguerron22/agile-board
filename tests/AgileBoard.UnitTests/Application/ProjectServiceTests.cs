using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Pagination;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Application.Features.Projects;
using AgileBoard.Domain.Entities;
using AgileBoard.Domain.Enums;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace AgileBoard.UnitTests.Application;

public sealed class ProjectServiceTests
{
    private readonly IProjectAccessService _access = Substitute.For<IProjectAccessService>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly IDateTimeProvider _clock = Substitute.For<IDateTimeProvider>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IBoardRealtimeNotifier _notifier = Substitute.For<IBoardRealtimeNotifier>();

    [Fact]
    public async Task GetPagedAsync_FiltersProjectsByPartialName()
    {
        var userId = Guid.NewGuid();
        _currentUser.UserId.Returns(userId);

        var repository = new FakeProjectRepository(new[]
        {
            Summary("Scrum Alpha"),
            Summary("Kanban Beta"),
            Summary("Scrum Gamma")
        });

        var service = new ProjectService(repository, _access, _currentUser, _clock, _unitOfWork, _notifier);

        var result = await service.GetPagedAsync(
            new ProjectListQuery { PageNumber = 1, PageSize = 10, Search = "scrum" },
            CancellationToken.None);

        result.TotalItems.Should().Be(2);
        result.Items.Select(p => p.Name).Should().BeEquivalentTo("Scrum Alpha", "Scrum Gamma");
    }

    [Fact]
    public async Task GetPagedAsync_WithoutSearch_ReturnsAllProjectsPaged()
    {
        _currentUser.UserId.Returns(Guid.NewGuid());

        var repository = new FakeProjectRepository(new[]
        {
            Summary("Scrum Alpha"),
            Summary("Kanban Beta"),
            Summary("Scrum Gamma")
        });

        var service = new ProjectService(repository, _access, _currentUser, _clock, _unitOfWork, _notifier);

        var result = await service.GetPagedAsync(
            new ProjectListQuery { PageNumber = 1, PageSize = 2 },
            CancellationToken.None);

        result.TotalItems.Should().Be(3);
        result.TotalPages.Should().Be(2);
        result.Items.Should().HaveCount(2);
        result.HasNextPage.Should().BeTrue();
    }

    private static ProjectSummaryDto Summary(string name)
        => new(Guid.NewGuid(), name, null, ProjectStatus.Active, new DateOnly(2024, 1, 1), null, Guid.NewGuid());

    /// <summary>
    /// Doble en memoria que reproduce el contrato de <see cref="IProjectRepository"/>
    /// para el listado paginado: filtra por coincidencia parcial de nombre (sin
    /// distinguir mayúsculas) y por estado, y pagina en memoria.
    /// </summary>
    private sealed class FakeProjectRepository : IProjectRepository
    {
        private readonly IReadOnlyList<ProjectSummaryDto> _projects;

        public FakeProjectRepository(IReadOnlyList<ProjectSummaryDto> projects) => _projects = projects;

        public Task<PagedResult<ProjectSummaryDto>> GetPagedForUserAsync(
            Guid userId,
            ProjectListQuery query,
            CancellationToken cancellationToken = default)
        {
            var pageNumber = PaginationDefaults.NormalizePageNumber(query.PageNumber);
            var pageSize = PaginationDefaults.NormalizePageSize(query.PageSize);

            IEnumerable<ProjectSummaryDto> filtered = _projects;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                filtered = filtered.Where(p => p.Name.Contains(query.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (query.Status.HasValue)
            {
                filtered = filtered.Where(p => p.Status == query.Status.Value);
            }

            var materialized = filtered.ToList();
            var page = materialized.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return Task.FromResult(new PagedResult<ProjectSummaryDto>(page, pageNumber, pageSize, materialized.Count));
        }

        public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<Project?> GetByIdWithMembersAsync(Guid projectId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<ProjectDetailDto?> GetDetailAsync(Guid projectId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public void Add(Project project) => throw new NotSupportedException();

        public void Remove(Project project) => throw new NotSupportedException();
    }
}
