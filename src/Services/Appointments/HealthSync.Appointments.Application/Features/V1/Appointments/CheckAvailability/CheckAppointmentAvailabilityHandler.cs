using FluentValidation;
using HealthSync.Appointments.Application.Abstractions;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.CheckAvailability;

public sealed class CheckAppointmentAvailabilityHandler(
    IAppointmentAvailabilityChecker availabilityChecker,
    IValidator<CheckAppointmentAvailabilityRequest> validator)
{
    public async Task<CheckAppointmentAvailabilityResponse> HandleAsync(CheckAppointmentAvailabilityRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        await availabilityChecker.EnsureDoctorIsAvailableAsync(
            request.DoctorId,
            request.StartAt.ToUniversalTime(),
            request.EndAt.ToUniversalTime(),
            request.ExcludedAppointmentId,
            cancellationToken);
        return new CheckAppointmentAvailabilityResponse(true);
    }
}
