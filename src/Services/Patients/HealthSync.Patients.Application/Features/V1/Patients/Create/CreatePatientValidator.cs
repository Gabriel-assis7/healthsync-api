using FluentValidation;

namespace HealthSync.Patients.Application.Features.V1.Patients.Create;

public sealed class CreatePatientValidator : AbstractValidator<CreatePatientRequest>
{
    public CreatePatientValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .MaximumLength(50);
        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .MaximumLength(50);
        RuleFor(x => x.MiddleName)
            .NotEmpty()
            .WithMessage("Middle name is required")
            .MaximumLength(50);
        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Address is required")
            .MaximumLength(250);
        RuleFor(x => x.City)
            .NotEmpty()
            .WithMessage("City is required")
            .MaximumLength(50);
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email address")
            .MaximumLength(320);
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(30)
            .WithMessage("Phone number is required");
        RuleFor(x => x.State)
            .NotEmpty()
            .MaximumLength(2)
            .WithMessage("State must be 2 characters or less");
        RuleFor(x => x.Gender)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("Gender is required");
        RuleFor(x => x.Cpf)
            .NotEmpty()
            .Length(11)
            .WithMessage("CPF must be 11 characters");
        RuleFor(x => x.ZipCode)
            .NotEmpty()
            .MaximumLength(20)
            .WithMessage("Zip code is required");
        RuleFor(x => x.DateOfBirth)
            .Must(dateOfBirth => dateOfBirth < DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth must be in the past.");
    }
}
