using FluentValidation;

namespace HealthSync.Patients.Application.Features.V1.Patients.Update;

public sealed class UpdatePatientValidator : AbstractValidator<UpdatePatientRequest>
{
    public UpdatePatientValidator()
    {
        RuleFor(request => request.PatientId).NotEmpty();
        RuleFor(request => request.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(request => request.MiddleName).NotEmpty().MaximumLength(50);
        RuleFor(request => request.LastName).NotEmpty().MaximumLength(50);
        RuleFor(request => request.Address).NotEmpty().MaximumLength(255);
        RuleFor(request => request.City).NotEmpty().MaximumLength(50);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(request => request.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(request => request.State).NotEmpty().MaximumLength(2);
        RuleFor(request => request.Gender).NotEmpty().MaximumLength(50);
        RuleFor(request => request.Cpf).NotEmpty().Length(11);
        RuleFor(request => request.ZipCode).NotEmpty().MaximumLength(20);
        RuleFor(request => request.DateOfBirth)
            .Must(dateOfBirth => dateOfBirth < DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth must be in the past.");
    }
}
