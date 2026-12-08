using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Application.Contracts;
using MassTransit;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Cancel;

public sealed class CancelAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<CancelAppointmentCommand> validator)
{
    public async Task<AppointmentResponse?> HandleAsync(CancelAppointmentCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var appointment = await appointmentRepository.GetByIdAsync(command.Id, cancellationToken);
        if (appointment is null)
            return null;
        appointment.Cancel();
        await appointmentRepository.UpdateAsync(appointment, cancellationToken);
        await publishEndpoint.Publish(
            new AppointmentCancelled(appointment.Id) { AggregateVersion = appointment.AggregateVersion },
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AppointmentResponse.From(appointment);
    }
}
