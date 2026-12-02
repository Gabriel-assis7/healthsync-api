using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Update;

public sealed class UpdateDoctorValidator : AbstractValidator<UpdateDoctorRequest>
{
    public UpdateDoctorValidator()
    {
        RuleFor(request => request.DoctorId).NotEmpty();
        RuleFor(request => request.FirstName).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(request => request.LastName).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(request => request.PhoneNumber).NotEmpty().MinimumLength(3).MaximumLength(30);
        RuleFor(request => request.Specialty).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(request => request.LicenseNumber).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(request => request.ClinicAddress).NotEmpty().MinimumLength(3).MaximumLength(250);
    }
}
