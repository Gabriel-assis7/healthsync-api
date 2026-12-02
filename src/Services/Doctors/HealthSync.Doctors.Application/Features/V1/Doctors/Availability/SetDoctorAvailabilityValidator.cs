using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed class SetDoctorAvailabilityValidator : AbstractValidator<SetDoctorAvailabilityRequest>
{
    public SetDoctorAvailabilityValidator()
    {
        RuleFor(request => request.DoctorId).NotEmpty();
        RuleFor(request => request.StartAt).Must(startAt => startAt > DateTimeOffset.UtcNow)
            .WithMessage("Availability must start in the future.");
        RuleFor(request => request.EndAt).GreaterThan(request => request.StartAt)
            .WithMessage("Availability end must be after its start.");
    }
}
