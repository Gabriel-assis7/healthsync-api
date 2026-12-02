using FluentValidation;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Complete;

public sealed class CompleteAppointmentValidator : AbstractValidator<CompleteAppointmentCommand>
{
    public CompleteAppointmentValidator() => RuleFor(command => command.Id).NotEmpty();
}
