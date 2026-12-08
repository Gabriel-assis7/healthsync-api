using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Application.Contracts;
using HealthSync.Patients.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Patients.Application.Features.V1.Patients.Deactivate;

public sealed class DeactivatePatientHandler(
    IPatientRepository patientRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<DeactivatePatientRequest> validator)
{
    public async Task<PatientResponse> HandleAsync(
        DeactivatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var patient = await patientRepository.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new PatientNotFoundException(request.PatientId);
        patient.Deactivate();
        await patientRepository.UpdateAsync(patient, cancellationToken);
        await publishEndpoint.Publish(
            new PatientDeleted(patient.Id) { AggregateVersion = patient.AggregateVersion },
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return PatientResponse.From(patient);
    }
}
