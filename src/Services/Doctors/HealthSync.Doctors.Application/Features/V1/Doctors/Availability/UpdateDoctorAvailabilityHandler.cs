using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed class UpdateDoctorAvailabilityHandler(
    IDoctorRepository doctorRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<UpdateDoctorAvailabilityRequest> validator)
{
    public async Task<DoctorAvailabilityResponse> HandleAsync(UpdateDoctorAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctor = await doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken)
            ?? throw new DoctorNotFoundException(request.DoctorId);
        if (!doctor.IsActive)
            throw new DoctorAlreadyInactiveException(doctor.Id);

        var availability = await doctorRepository.GetAvailabilityByIdAsync(request.AvailabilityId, cancellationToken);
        if (availability is null || availability.DoctorId != doctor.Id)
            throw new DoctorAvailabilityNotFoundException(request.AvailabilityId);

        var startAt = request.StartAt.ToUniversalTime();
        var endAt = request.EndAt.ToUniversalTime();
        if (await doctorRepository.HasAvailabilityOverlapAsync(
                doctor.Id, startAt, endAt, availability.Id, cancellationToken))
            throw new InvalidDoctorValueException("availability overlaps an existing slot");

        availability.Update(startAt, endAt);
        await doctorRepository.UpdateAvailabilityAsync(availability, cancellationToken);
        await publishEndpoint.Publish(new DoctorAvailabilityUpdated(
            doctor.Id, availability.Id, availability.StartAt, availability.EndAt), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return DoctorAvailabilityResponse.From(availability);
    }
}
