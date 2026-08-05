using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Domain.Entities;
using FluentValidation;

namespace AgileBoard.Application.Validation;

public sealed class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título de la tarea es obligatorio.")
            .MaximumLength(BoardTask.MaxTitleLength);

        RuleFor(x => x.Description)
            .MaximumLength(BoardTask.MaxDescriptionLength)
            .When(x => x.Description is not null);

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("La prioridad no es válida.");

        RuleFor(x => x.BoardColumnId)
            .NotEqual(Guid.Empty).WithMessage("La columna es obligatoria.");

        RuleFor(x => x.AssigneeUserId)
            .NotEqual(Guid.Empty).WithMessage("El responsable no es válido.")
            .When(x => x.AssigneeUserId.HasValue);
    }
}

public sealed class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título de la tarea es obligatorio.")
            .MaximumLength(BoardTask.MaxTitleLength);

        RuleFor(x => x.Description)
            .MaximumLength(BoardTask.MaxDescriptionLength)
            .When(x => x.Description is not null);

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("La prioridad no es válida.");

        RuleFor(x => x.AssigneeUserId)
            .NotEqual(Guid.Empty).WithMessage("El responsable no es válido.")
            .When(x => x.AssigneeUserId.HasValue);
    }
}

public sealed class MoveTaskRequestValidator : AbstractValidator<MoveTaskRequest>
{
    public MoveTaskRequestValidator()
    {
        RuleFor(x => x.TargetColumnId)
            .NotEqual(Guid.Empty).WithMessage("La columna destino es obligatoria.");

        RuleFor(x => x.TargetPosition)
            .GreaterThanOrEqualTo(0).WithMessage("La posición destino debe ser mayor o igual a cero.");
    }
}

public sealed class TaskListQueryValidator : AbstractValidator<TaskListQuery>
{
    public TaskListQueryValidator()
    {
        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("La prioridad no es válida.")
            .When(x => x.Priority.HasValue);

        RuleFor(x => x.Search)
            .MaximumLength(200)
            .When(x => x.Search is not null);

        RuleFor(x => x.AssigneeUserId)
            .NotEqual(Guid.Empty).WithMessage("El responsable no es válido.")
            .When(x => x.AssigneeUserId.HasValue);
    }
}
