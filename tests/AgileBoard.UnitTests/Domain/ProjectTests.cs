using AgileBoard.Domain.Entities;
using AgileBoard.Domain.Enums;
using AgileBoard.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace AgileBoard.UnitTests.Domain;

public sealed class ProjectTests
{
    private static readonly DateTime Now = new(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly Guid OwnerId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public void Create_WhenExpectedEndBeforeStart_ThrowsDomainException()
    {
        var start = new DateOnly(2024, 6, 10);
        var end = new DateOnly(2024, 6, 1);

        var act = () => Project.Create("Proyecto", null, start, end, OwnerId, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*finalización no puede ser anterior*");
    }

    [Fact]
    public void Create_MakesOwnerAMemberWithOwnerRole()
    {
        var project = Project.Create("Proyecto", null, new DateOnly(2024, 6, 1), null, OwnerId, Now);

        project.Members.Should().ContainSingle();
        project.IsOwner(OwnerId).Should().BeTrue();
        project.Members.Single().Role.Should().Be(ProjectRole.Owner);
        project.Status.Should().Be(ProjectStatus.Planning);
    }

    [Fact]
    public void Create_WithBlankName_ThrowsDomainException()
    {
        var act = () => Project.Create("   ", null, new DateOnly(2024, 6, 1), null, OwnerId, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*nombre del proyecto es obligatorio*");
    }

    [Fact]
    public void RemoveMember_WhenTargetIsOwner_ThrowsDomainException()
    {
        var project = Project.Create("Proyecto", null, new DateOnly(2024, 6, 1), null, OwnerId, Now);

        var act = () => project.RemoveMember(OwnerId, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*propietario*");
    }

    [Fact]
    public void AddMember_WhenAlreadyMember_ThrowsDomainException()
    {
        var project = Project.Create("Proyecto", null, new DateOnly(2024, 6, 1), null, OwnerId, Now);
        var otherUser = Guid.Parse("22222222-2222-2222-2222-222222222222");
        project.AddMember(otherUser, Now);

        var act = () => project.AddMember(otherUser, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*ya es miembro*");
    }
}
