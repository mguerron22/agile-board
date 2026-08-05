using AgileBoard.Application.Contracts.Members;
using AgileBoard.Domain.ValueObjects;
using FluentValidation;

namespace AgileBoard.Application.Validation;

public sealed class AddMemberRequestValidator : AbstractValidator<AddMemberRequest>
{
    public AddMemberRequestValidator()
    {
        RuleFor(x => x)
            .Must(HasIdentifier)
            .WithMessage("Debe indicar el correo o el identificador del usuario a agregar.");

        RuleFor(x => x.Email)
            .MaximumLength(EmailAddress.MaxLength)
            .EmailAddress().WithMessage("El correo no tiene un formato válido.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.UserId)
            .NotEqual(Guid.Empty).WithMessage("El identificador del usuario no es válido.")
            .When(x => x.UserId.HasValue);
    }

    private static bool HasIdentifier(AddMemberRequest request)
        => !string.IsNullOrWhiteSpace(request.Email)
           || (request.UserId.HasValue && request.UserId.Value != Guid.Empty);
}
