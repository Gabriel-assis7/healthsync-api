using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.GetAll;

public sealed class GetAllDoctorsHandler(IDoctorRepository doctorRepository)
{
    public async Task<IReadOnlyList<DoctorResponse>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var doctors = await doctorRepository.GetAllAsync(cancellationToken);
        return doctors.Select(DoctorResponse.From).ToArray();
    }
}
