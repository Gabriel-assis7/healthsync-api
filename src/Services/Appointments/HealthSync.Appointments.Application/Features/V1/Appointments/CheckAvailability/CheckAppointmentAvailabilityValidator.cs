using FluentValidation;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.CheckAvailability;

public sealed class CheckAppointmentAvailabilityValidator : AbstractValidator<CheckAppointmentAvailabilityRequest>
{
    public CheckAppointmentAvailabilityValidator()
    {
        RuleFor(request => request.DoctorId).NotEmpty();
        RuleFor(request => request.ExcludedAppointmentId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty);
        RuleFor(request => request.StartAt).Must(startAt => startAt > DateTimeOffset.UtcNow)
            .WithMessage("Appointment must start in the future.");
        RuleFor(request => request.EndAt).GreaterThan(request => request.StartAt)
            .WithMessage("Appointment end must be after its start.");
    }
}
