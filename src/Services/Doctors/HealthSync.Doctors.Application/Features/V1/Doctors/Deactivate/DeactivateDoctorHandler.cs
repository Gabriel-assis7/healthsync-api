using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Deactivate;

public sealed class DeactivateDoctorHandler(
    IDoctorRepository doctorRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<DeactivateDoctorRequest> validator)
{
    public async Task<DoctorResponse> HandleAsync(DeactivateDoctorRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctor = await doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken)
            ?? throw new DoctorNotFoundException(request.DoctorId);
        doctor.Deactivate();
        await doctorRepository.UpdateAsync(doctor, cancellationToken);
        await publishEndpoint.Publish(
            new DoctorDeleted(doctor.Id) { AggregateVersion = doctor.AggregateVersion },
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return DoctorResponse.From(doctor);
    }
}
