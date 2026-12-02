using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Application.Contracts;

namespace HealthSync.Patients.Application.Features.V1.Patients.GetAll;

public sealed class GetAllPatientsHandler(IPatientRepository patientRepository)
{
    public async Task<IReadOnlyList<PatientResponse>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var patients = await patientRepository.GetAllAsync(cancellationToken);
        return patients.Select(PatientResponse.From).ToArray();
    }
}
