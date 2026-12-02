using HealthSync.Doctors.Domain.Entities;

namespace HealthSync.Doctors.Application.Abstractions;

public interface IDoctorRepository
{
    Task AddAsync(Doctor doctor, CancellationToken cancellationToken = default);
    Task<Doctor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Doctor?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Doctor?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Doctor>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Doctor>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Doctor>> GetBySpecialtyAsync(string specialty, CancellationToken cancellationToken = default);
    Task AddAvailabilityAsync(DoctorAvailability availability, CancellationToken cancellationToken = default);
    Task<DoctorAvailability?> GetAvailabilityByIdAsync(Guid availabilityId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DoctorAvailability>> GetAvailabilityAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<bool> HasAvailabilityOverlapAsync(Guid doctorId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludedAvailabilityId = null, CancellationToken cancellationToken = default);
    Task UpdateAvailabilityAsync(DoctorAvailability availability, CancellationToken cancellationToken = default);
    Task UpdateAsync(Doctor doctor, CancellationToken cancellationToken = default);
}
