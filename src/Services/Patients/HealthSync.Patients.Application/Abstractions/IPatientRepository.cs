using HealthSync.Patients.Domain.Entities;

namespace HealthSync.Patients.Application.Abstractions;

public interface IPatientRepository
{
    Task AddAsync(Patient patient, CancellationToken cancellationToken = default);
    Task<Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Patient?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Patient>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(Patient patient, CancellationToken cancellationToken = default);
    Task RemoveAsync(Patient patient, CancellationToken cancellationToken = default);
}
