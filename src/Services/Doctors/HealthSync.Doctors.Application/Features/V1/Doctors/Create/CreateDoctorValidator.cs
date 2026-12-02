using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Create
{
    public class CreateDoctorValidator : AbstractValidator<CreateDoctorRequest>
    {
        public CreateDoctorValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(50)
                .MinimumLength(3)
                .WithMessage("First name must be between 3 and 50 characters");
            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(50)
                .MinimumLength(3)
                .WithMessage("Last name must be between 3 and 50 characters");
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(320);
            RuleFor(x => x.Specialty)
                .NotEmpty()
                .MaximumLength(100)
                .MinimumLength(3)
                .WithMessage("Specialty must be between 3 and 100 characters");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MaximumLength(30)
                .MinimumLength(3)
                .WithMessage("Phone number must be between 3 and 30 characters");
            RuleFor(x => x.ClinicAddress)
                .NotEmpty()
                .MaximumLength(250)
                .MinimumLength(3)
                .WithMessage("Clinic address must be between 3 and 250 characters");
            RuleFor(x => x.LicenseNumber)
                .NotEmpty()
                .MaximumLength(50)
                .MinimumLength(3)
                .WithMessage("License number must be between 3 and 50 characters");
        }
    }
}
