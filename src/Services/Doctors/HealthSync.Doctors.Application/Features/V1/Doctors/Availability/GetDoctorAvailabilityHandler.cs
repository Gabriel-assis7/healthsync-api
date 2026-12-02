using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Exceptions;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed class GetDoctorAvailabilityHandler(
    IDoctorRepository doctorRepository,
    IValidator<GetDoctorAvailabilityRequest> validator)
{
    public async Task<IReadOnlyList<DoctorAvailabilityResponse>> HandleAsync(GetDoctorAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        if (await doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken) is null)
            throw new DoctorNotFoundException(request.DoctorId);
        var availability = await doctorRepository.GetAvailabilityAsync(request.DoctorId, cancellationToken);
        return availability.Select(DoctorAvailabilityResponse.From).ToArray();
    }
}
