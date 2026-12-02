using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.GetBySpecialty;

public sealed class GetDoctorsBySpecialtyHandler(
    IDoctorRepository doctorRepository,
    IValidator<GetDoctorsBySpecialtyRequest> validator)
{
    public async Task<IReadOnlyList<DoctorResponse>> HandleAsync(GetDoctorsBySpecialtyRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctors = await doctorRepository.GetBySpecialtyAsync(request.Specialty, cancellationToken);
        return doctors.Select(DoctorResponse.From).ToArray();
    }
}
