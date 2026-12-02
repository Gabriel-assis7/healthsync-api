using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Deactivate;

public sealed class DeactivateDoctorValidator : AbstractValidator<DeactivateDoctorRequest>
{
    public DeactivateDoctorValidator() => RuleFor(request => request.DoctorId).NotEmpty();
}
