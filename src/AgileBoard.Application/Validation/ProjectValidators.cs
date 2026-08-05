using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Domain.Entities;
using FluentValidation;

namespace AgileBoard.Application.Validation;

public sealed class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del proyecto es obligatorio.")
            .MaximumLength(Project.MaxNameLength);

        RuleFor(x => x.Description)
            .MaximumLength(Project.MaxDescriptionLength)
            .When(x => x.Description is not null);

        RuleFor(x => x.StartDate)
            .NotEqual(default(DateOnly)).WithMessage("La fecha de inicio es obligatoria.");

        RuleFor(x => x.ExpectedEndDate)
            .Must((request, expectedEndDate) => expectedEndDate is null || expectedEndDate.Value >= request.StartDate)
            .WithMessage("La fecha esperada de finalización no puede ser anterior a la fecha de inicio.");
    }
}

public sealed class UpdateProjectRequestValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del proyecto es obligatorio.")
            .MaximumLength(Project.MaxNameLength);

        RuleFor(x => x.Description)
            .MaximumLength(Project.MaxDescriptionLength)
            .When(x => x.Description is not null);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado del proyecto no es válido.");

        RuleFor(x => x.StartDate)
            .NotEqual(default(DateOnly)).WithMessage("La fecha de inicio es obligatoria.");

        RuleFor(x => x.ExpectedEndDate)
            .Must((request, expectedEndDate) => expectedEndDate is null || expectedEndDate.Value >= request.StartDate)
            .WithMessage("La fecha esperada de finalización no puede ser anterior a la fecha de inicio.");
    }
}

public sealed class ProjectListQueryValidator : AbstractValidator<ProjectListQuery>
{
    public ProjectListQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("El número de página debe ser mayor o igual a 1.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("El tamaño de página debe ser mayor o igual a 1.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado del filtro no es válido.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.Search)
            .MaximumLength(200)
            .When(x => x.Search is not null);
    }
}
