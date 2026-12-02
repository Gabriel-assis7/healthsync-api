using FluentValidation;
using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Application.Contracts;
using HealthSync.Patients.Domain.Exceptions;

namespace HealthSync.Patients.Application.Features.V1.Patients.GetById;

public sealed class GetPatientByIdHandler(
    IPatientRepository patientRepository,
    IValidator<GetPatientByIdRequest> validator)
{
    public async Task<PatientResponse> HandleAsync(
        GetPatientByIdRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var patient = await patientRepository.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new PatientNotFoundException(request.PatientId);
        return PatientResponse.From(patient);
    }
}
