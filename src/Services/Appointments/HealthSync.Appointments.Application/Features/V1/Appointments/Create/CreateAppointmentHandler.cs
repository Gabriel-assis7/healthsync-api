using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Application.Contracts;
using HealthSync.Appointments.Domain.Entities;
using HealthSync.Appointments.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.Create;

public sealed class CreateAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IAppointmentAvailabilityChecker availabilityChecker,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<CreateAppointmentRequest> validator)
{
    public async Task<AppointmentResponse> HandleAsync(CreateAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        if (!await appointmentRepository.IsPatientActiveAsync(request.PatientId, cancellationToken))
            throw new InvalidAppointmentParticipantException("patient");

        var startAt = request.StartAt.ToUniversalTime();
        var endAt = request.EndAt.ToUniversalTime();
        await availabilityChecker.EnsureDoctorIsAvailableAsync(
            request.DoctorId, startAt, endAt, cancellationToken: cancellationToken);

        var appointment = new Appointment(request.PatientId, request.DoctorId, startAt, endAt);
        await appointmentRepository.AddAsync(appointment, cancellationToken);
        await publishEndpoint.Publish(new AppointmentCreated(
            appointment.Id, appointment.PatientId, appointment.DoctorId, appointment.StartAt, appointment.EndAt)
        {
            AggregateVersion = appointment.AggregateVersion
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AppointmentResponse.From(appointment);
    }
}
