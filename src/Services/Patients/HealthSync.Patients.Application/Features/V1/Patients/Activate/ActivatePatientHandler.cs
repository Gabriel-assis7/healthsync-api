using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Application.Contracts;
using HealthSync.Patients.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Patients.Application.Features.V1.Patients.Activate;

public sealed class ActivatePatientHandler(
    IPatientRepository patientRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<ActivatePatientRequest> validator)
{
    public async Task<PatientResponse> HandleAsync(
        ActivatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var patient = await patientRepository.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new PatientNotFoundException(request.PatientId);
        patient.Activate();
        await patientRepository.UpdateAsync(patient, cancellationToken);
        await publishEndpoint.Publish(new PatientActivated(patient.Id), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return PatientResponse.From(patient);
    }
}
