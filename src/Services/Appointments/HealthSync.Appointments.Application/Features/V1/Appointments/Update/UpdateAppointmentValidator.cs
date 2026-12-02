using FluentValidation;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Update;

public sealed class UpdateAppointmentValidator : AbstractValidator<UpdateAppointmentRequest>
{
    public UpdateAppointmentValidator()
    {
        RuleFor(request => request.DoctorId).NotEmpty();
        RuleFor(request => request.StartAt).Must(startAt => startAt > DateTimeOffset.UtcNow)
            .WithMessage("Appointment must start in the future.");
        RuleFor(request => request.EndAt).GreaterThan(request => request.StartAt)
            .WithMessage("Appointment end must be after its start.");
    }
}
