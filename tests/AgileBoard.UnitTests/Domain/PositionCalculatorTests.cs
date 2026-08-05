using AgileBoard.Domain.Services;
using FluentAssertions;
using Xunit;

namespace AgileBoard.UnitTests.Domain;

public sealed class PositionCalculatorTests
{
    private static readonly Guid A = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
    private static readonly Guid B = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002");
    private static readonly Guid C = Guid.Parse("cccccccc-0000-0000-0000-000000000003");
    private static readonly Guid D = Guid.Parse("dddddddd-0000-0000-0000-000000000004");
    private static readonly Guid X = Guid.Parse("eeeeeeee-0000-0000-0000-000000000005");
    private static readonly Guid Y = Guid.Parse("ffffffff-0000-0000-0000-000000000006");

    private static IReadOnlyList<Guid> OrderOf(IEnumerable<PositionAssignment> assignments)
        => assignments.OrderBy(a => a.Position).Select(a => a.Id).ToList();

    [Fact]
    public void Reorder_MovingForwardInSameColumn_ProducesContiguousOrder()
    {
        var current = new[] { A, B, C, D };

        var result = PositionCalculator.Reorder(current, A, targetPosition: 2);

        OrderOf(result).Should().Equal(B, C, A, D);
        result.Should().Contain(a => a.Id == A && a.Position == 2);
        result.Select(a => a.Position).Should().Equal(0, 1, 2, 3);
    }

    [Fact]
    public void Reorder_MovingBackwardInSameColumn_ProducesContiguousOrder()
    {
        var current = new[] { A, B, C, D };

        var result = PositionCalculator.Reorder(current, D, targetPosition: 1);

        OrderOf(result).Should().Equal(A, D, B, C);
        result.Should().Contain(a => a.Id == D && a.Position == 1);
    }

    [Fact]
    public void Reorder_TargetPositionBeyondEnd_PlacesItemLast()
    {
        var current = new[] { A, B, C };

        var result = PositionCalculator.Reorder(current, A, targetPosition: 99);

        OrderOf(result).Should().Equal(B, C, A);
    }

    [Fact]
    public void MoveAcross_ToAnotherColumn_NormalizesBothColumns()
    {
        var source = new[] { A, B, C };
        var target = new[] { X, Y };

        var result = PositionCalculator.MoveAcross(source, target, B, targetPosition: 1);

        OrderOf(result.SourceColumn).Should().Equal(A, C);
        result.SourceColumn.Select(a => a.Position).Should().Equal(0, 1);

        OrderOf(result.TargetColumn).Should().Equal(X, B, Y);
        result.TargetColumn.Select(a => a.Position).Should().Equal(0, 1, 2);
    }

    [Fact]
    public void Normalize_AssignsDensePositionsFromZero()
    {
        var result = PositionCalculator.Normalize(new[] { C, A, B });

        result.Should().Equal(
            new PositionAssignment(C, 0),
            new PositionAssignment(A, 1),
            new PositionAssignment(B, 2));
    }
}
