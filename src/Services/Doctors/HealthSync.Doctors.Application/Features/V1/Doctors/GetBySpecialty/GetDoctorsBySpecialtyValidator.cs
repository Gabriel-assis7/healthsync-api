using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.GetBySpecialty;

public sealed class GetDoctorsBySpecialtyValidator : AbstractValidator<GetDoctorsBySpecialtyRequest>
{
    public GetDoctorsBySpecialtyValidator() =>
        RuleFor(request => request.Specialty).NotEmpty().MaximumLength(100);
}
