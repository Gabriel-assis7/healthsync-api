using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Appointments.Infrastructure.Persistence.Repositories;

public sealed class AppointmentRepository(AppointmentDbContext dbContext) : IAppointmentRepository
{
    public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        await dbContext.Appointments.AddAsync(appointment, cancellationToken);
    }

    public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Appointments.SingleOrDefaultAsync(
            appointment => appointment.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> GetAllAsync(
        Guid? patientId = null,
        Guid? doctorId = null,
        Appointment.AppointmentStatus? status = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Appointments.AsNoTracking().AsQueryable();
        if (patientId.HasValue)
            query = query.Where(appointment => appointment.PatientId == patientId.Value);
        if (doctorId.HasValue)
            query = query.Where(appointment => appointment.DoctorId == doctorId.Value);
        if (status.HasValue)
            query = query.Where(appointment => appointment.Status == status.Value);
        if (from.HasValue)
            query = query.Where(appointment => appointment.StartAt >= from.Value);
        if (to.HasValue)
            query = query.Where(appointment => appointment.StartAt <= to.Value);

        return await query.OrderBy(appointment => appointment.StartAt).ToListAsync(cancellationToken);
    }

    public Task<bool> IsPatientActiveAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        dbContext.PatientReadModels.AnyAsync(
            patient => patient.PatientId == patientId && patient.IsActive,
            cancellationToken);

    public Task<bool> HasDoctorConflictAsync(
        Guid doctorId,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        Guid? excludedAppointmentId = null,
        CancellationToken cancellationToken = default) =>
        dbContext.Appointments.AnyAsync(appointment =>
            appointment.DoctorId == doctorId &&
            appointment.Status == Appointment.AppointmentStatus.Scheduled &&
            appointment.StartAt < endAt &&
            appointment.EndAt > startAt &&
            (!excludedAppointmentId.HasValue || appointment.Id != excludedAppointmentId.Value),
            cancellationToken);

    public Task UpdateAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        cancellationToken.ThrowIfCancellationRequested();
        dbContext.Appointments.Update(appointment);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        cancellationToken.ThrowIfCancellationRequested();
        dbContext.Appointments.Remove(appointment);
        return Task.CompletedTask;
    }
}
