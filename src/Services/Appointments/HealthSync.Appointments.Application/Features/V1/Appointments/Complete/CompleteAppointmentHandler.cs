using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Application.Contracts;
using MassTransit;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Complete;

public sealed class CompleteAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<CompleteAppointmentCommand> validator)
{
    public async Task<AppointmentResponse?> HandleAsync(CompleteAppointmentCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var appointment = await appointmentRepository.GetByIdAsync(command.Id, cancellationToken);
        if (appointment is null)
            return null;
        appointment.Complete();
        await appointmentRepository.UpdateAsync(appointment, cancellationToken);
        await publishEndpoint.Publish(
            new AppointmentCompleted(appointment.Id) { AggregateVersion = appointment.AggregateVersion },
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AppointmentResponse.From(appointment);
    }
}
