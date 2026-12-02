using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Appointments.Infrastructure.Persistence.Services;

public sealed class AppointmentAvailabilityChecker(
    AppointmentDbContext dbContext,
    IAppointmentRepository appointmentRepository) : IAppointmentAvailabilityChecker
{
    public async Task EnsureDoctorIsAvailableAsync(
        Guid doctorId,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        Guid? excludedAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        var doctorIsActive = await dbContext.DoctorReadModels.AnyAsync(
            doctor => doctor.DoctorId == doctorId && doctor.IsActive,
            cancellationToken);
        if (!doctorIsActive)
            throw new DoctorUnavailableException(doctorId);

        if (await appointmentRepository.HasDoctorConflictAsync(
                doctorId, startAt, endAt, excludedAppointmentId, cancellationToken))
            throw new DoctorUnavailableException(doctorId);
    }
}
