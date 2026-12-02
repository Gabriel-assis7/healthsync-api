using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Doctors.Infrastructure.Persistence.Repositories;

public sealed class DoctorRepository(DoctorDbContext dbContext) : IDoctorRepository
{
    public async Task AddAsync(Doctor doctor, CancellationToken cancellationToken = default)
    {
        await dbContext.Doctors.AddAsync(doctor, cancellationToken);
    }

    public async Task<Doctor?> GetByIdAsync(
    Guid id,
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Doctors
            .SingleOrDefaultAsync(
                doctor => doctor.Id == id,
                cancellationToken);
    }

    public async Task<Doctor?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await dbContext.Doctors
            .SingleOrDefaultAsync(
                doctor => doctor.Email == normalizedEmail,
                cancellationToken);
    }

    public async Task<Doctor?> GetByLicenseNumberAsync(
        string licenseNumber,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(licenseNumber);
        var normalizedLicense = licenseNumber.Trim().ToUpperInvariant();

        return await dbContext.Doctors.SingleOrDefaultAsync(
            doctor => doctor.LicenseNumber.ToUpper() == normalizedLicense,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Doctor>> SearchAsync(
        string searchTerm,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);
        var term = searchTerm.Trim().ToLowerInvariant();

        return await dbContext.Doctors.AsNoTracking()
            .Where(doctor => doctor.IsActive &&
                (doctor.FirstName.ToLower().Contains(term) ||
                 doctor.LastName.ToLower().Contains(term) ||
                 doctor.Email.ToLower().Contains(term) ||
                 doctor.PhoneNumber.ToLower().Contains(term) ||
                 doctor.LicenseNumber.ToLower().Contains(term) ||
                 doctor.Specialty.ToLower().Contains(term)))
            .OrderBy(doctor => doctor.LastName)
            .ThenBy(doctor => doctor.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Doctor>> GetBySpecialtyAsync(
        string specialty,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(specialty);
        var normalizedSpecialty = specialty.Trim().ToLowerInvariant();

        return await dbContext.Doctors.AsNoTracking()
            .Where(doctor => doctor.IsActive && doctor.Specialty.ToLower() == normalizedSpecialty)
            .OrderBy(doctor => doctor.LastName)
            .ThenBy(doctor => doctor.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAvailabilityAsync(
        DoctorAvailability availability,
        CancellationToken cancellationToken = default)
    {
        await dbContext.DoctorAvailabilities.AddAsync(availability, cancellationToken);
    }

    public async Task<DoctorAvailability?> GetAvailabilityByIdAsync(
        Guid availabilityId,
        CancellationToken cancellationToken = default) =>
        await dbContext.DoctorAvailabilities.SingleOrDefaultAsync(
            availability => availability.Id == availabilityId,
            cancellationToken);

    public async Task<IReadOnlyList<DoctorAvailability>> GetAvailabilityAsync(
        Guid doctorId,
        CancellationToken cancellationToken = default) =>
        await dbContext.DoctorAvailabilities.AsNoTracking()
            .Where(availability => availability.DoctorId == doctorId && availability.EndAt > DateTimeOffset.UtcNow)
            .OrderBy(availability => availability.StartAt)
            .ToListAsync(cancellationToken);

    public Task<bool> HasAvailabilityOverlapAsync(
        Guid doctorId,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        Guid? excludedAvailabilityId = null,
        CancellationToken cancellationToken = default) =>
        dbContext.DoctorAvailabilities.AnyAsync(
            availability => availability.DoctorId == doctorId &&
                availability.StartAt < endAt &&
                availability.EndAt > startAt &&
                (!excludedAvailabilityId.HasValue || availability.Id != excludedAvailabilityId.Value),
            cancellationToken);

    public async Task UpdateAvailabilityAsync(
        DoctorAvailability availability,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(availability);
        dbContext.DoctorAvailabilities.Update(availability);
        await Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Doctor>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Doctors
            .AsNoTracking()
            .OrderBy(doctor => doctor.LastName)
            .ThenBy(doctor => doctor.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(
    Doctor doctor,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(doctor);
        cancellationToken.ThrowIfCancellationRequested();

        dbContext.Doctors.Update(doctor);
        await Task.CompletedTask;
    }
}
