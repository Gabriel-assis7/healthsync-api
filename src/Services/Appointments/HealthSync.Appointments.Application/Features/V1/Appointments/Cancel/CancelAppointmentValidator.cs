using FluentValidation;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Cancel;

public sealed class CancelAppointmentValidator : AbstractValidator<CancelAppointmentCommand>
{
    public CancelAppointmentValidator() => RuleFor(command => command.Id).NotEmpty();
}
