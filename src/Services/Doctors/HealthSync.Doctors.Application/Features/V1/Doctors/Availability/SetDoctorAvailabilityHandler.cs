using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Entities;
using HealthSync.Doctors.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed class SetDoctorAvailabilityHandler(
    IDoctorRepository doctorRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<SetDoctorAvailabilityRequest> validator)
{
    public async Task<DoctorAvailabilityResponse> HandleAsync(SetDoctorAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctor = await doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken)
            ?? throw new DoctorNotFoundException(request.DoctorId);
        if (!doctor.IsActive)
            throw new DoctorAlreadyInactiveException(doctor.Id);

        var startAt = request.StartAt.ToUniversalTime();
        var endAt = request.EndAt.ToUniversalTime();
        if (await doctorRepository.HasAvailabilityOverlapAsync(
                doctor.Id, startAt, endAt, cancellationToken: cancellationToken))
            throw new InvalidDoctorValueException("availability overlaps an existing slot");

        var availability = new DoctorAvailability(doctor.Id, startAt, endAt);
        await doctorRepository.AddAvailabilityAsync(availability, cancellationToken);
        await publishEndpoint.Publish(new DoctorAvailabilitySet(
            doctor.Id, availability.Id, availability.StartAt, availability.EndAt), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return DoctorAvailabilityResponse.From(availability);
    }
}
