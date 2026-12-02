using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Activate;

public sealed class ActivateDoctorValidator : AbstractValidator<ActivateDoctorRequest>
{
    public ActivateDoctorValidator() => RuleFor(request => request.DoctorId).NotEmpty();
}
