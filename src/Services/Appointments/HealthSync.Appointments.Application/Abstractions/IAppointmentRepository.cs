using HealthSync.Appointments.Domain.Entities;

namespace HealthSync.Appointments.Application.Abstractions;

public interface IAppointmentRepository
{
    Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default);
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> GetAllAsync(
        Guid? patientId = null,
        Guid? doctorId = null,
        Appointment.AppointmentStatus? status = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default);
    Task<bool> IsPatientActiveAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<bool> HasDoctorConflictAsync(Guid doctorId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludedAppointmentId = null, CancellationToken cancellationToken = default);
    Task UpdateAsync(Appointment appointment, CancellationToken cancellationToken = default);
    Task RemoveAsync(Appointment appointment, CancellationToken cancellationToken = default);
}
