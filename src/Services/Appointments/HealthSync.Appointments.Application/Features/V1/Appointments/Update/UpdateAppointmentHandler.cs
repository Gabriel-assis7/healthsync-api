using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Application.Contracts;
using HealthSync.Appointments.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Update;

public sealed class UpdateAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IAppointmentAvailabilityChecker availabilityChecker,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<UpdateAppointmentRequest> validator)
{
    public async Task<AppointmentResponse?> HandleAsync(Guid appointmentId, UpdateAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var appointment = await appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
        if (appointment is null)
            return null;

        var startAt = request.StartAt.ToUniversalTime();
        var endAt = request.EndAt.ToUniversalTime();
        await availabilityChecker.EnsureDoctorIsAvailableAsync(
            request.DoctorId, startAt, endAt, appointment.Id, cancellationToken);
        appointment.UpdateSchedule(request.DoctorId, startAt, endAt);
        await appointmentRepository.UpdateAsync(appointment, cancellationToken);
        await publishEndpoint.Publish(new AppointmentUpdated(
            appointment.Id, appointment.PatientId, appointment.DoctorId, appointment.StartAt, appointment.EndAt)
        {
            AggregateVersion = appointment.AggregateVersion
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AppointmentResponse.From(appointment);
    }
}
