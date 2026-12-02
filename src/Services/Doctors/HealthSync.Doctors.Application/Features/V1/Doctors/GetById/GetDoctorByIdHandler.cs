using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Exceptions;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.GetById;

public sealed class GetDoctorByIdHandler(
    IDoctorRepository doctorRepository,
    IValidator<GetDoctorByIdRequest> validator)
{
    public async Task<DoctorResponse> HandleAsync(GetDoctorByIdRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctor = await doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken)
            ?? throw new DoctorNotFoundException(request.DoctorId);
        return DoctorResponse.From(doctor);
    }
}
