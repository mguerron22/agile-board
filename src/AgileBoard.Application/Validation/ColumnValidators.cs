using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Domain.Entities;
using FluentValidation;

namespace AgileBoard.Application.Validation;

public sealed class CreateColumnRequestValidator : AbstractValidator<CreateColumnRequest>
{
    public CreateColumnRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la columna es obligatorio.")
            .MaximumLength(BoardColumn.MaxNameLength);
    }
}

public sealed class UpdateColumnRequestValidator : AbstractValidator<UpdateColumnRequest>
{
    public UpdateColumnRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la columna es obligatorio.")
            .MaximumLength(BoardColumn.MaxNameLength);
    }
}

public sealed class ReorderColumnsRequestValidator : AbstractValidator<ReorderColumnsRequest>
{
    public ReorderColumnsRequestValidator()
    {
        RuleFor(x => x.Columns)
            .NotEmpty().WithMessage("Debe enviar al menos una columna para reordenar.");

        RuleForEach(x => x.Columns).ChildRules(column =>
        {
            column.RuleFor(c => c.ColumnId)
                .NotEqual(Guid.Empty).WithMessage("El identificador de columna no es válido.");

            column.RuleFor(c => c.Position)
                .GreaterThanOrEqualTo(0).WithMessage("La posición debe ser mayor o igual a cero.");
        });

        RuleFor(x => x.Columns)
            .Must(HaveUniqueIds).WithMessage("No se permiten identificadores de columna repetidos.")
            .Must(HaveContiguousPositions).WithMessage("Las posiciones deben formar un rango válido de 0 a n-1 sin repeticiones.")
            .When(x => x.Columns.Count > 0);
    }

    private static bool HaveUniqueIds(IReadOnlyList<ColumnPositionItem> columns)
        => columns.Select(c => c.ColumnId).Distinct().Count() == columns.Count;

    private static bool HaveContiguousPositions(IReadOnlyList<ColumnPositionItem> columns)
    {
        var expected = Enumerable.Range(0, columns.Count);
        var actual = columns.Select(c => c.Position).OrderBy(p => p);
        return actual.SequenceEqual(expected);
    }
}
