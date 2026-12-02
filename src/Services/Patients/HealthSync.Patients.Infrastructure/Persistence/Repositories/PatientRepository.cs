using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Patients.Infrastructure.Persistence.Repositories;

public sealed class PatientRepository(PatientDbContext dbContext) : IPatientRepository
{
    public async Task AddAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        await dbContext.Patients.AddAsync(patient, cancellationToken);
    }

    public async Task<Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Patients.SingleOrDefaultAsync(
            patient => patient.Id == id,
            cancellationToken);
    }

    public async Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await dbContext.Patients.SingleOrDefaultAsync(
            patient => patient.Email == normalizedEmail,
            cancellationToken);
    }

    public async Task<Patient?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cpf);

        var normalizedCpf = cpf.Trim();
        return await dbContext.Patients.SingleOrDefaultAsync(
            patient => patient.Cpf == normalizedCpf,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Patient>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Patients
            .AsNoTracking()
            .OrderBy(patient => patient.LastName)
            .ThenBy(patient => patient.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(patient);
        cancellationToken.ThrowIfCancellationRequested();
        dbContext.Patients.Update(patient);
        await Task.CompletedTask;
    }

    public async Task RemoveAsync(Patient patient, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(patient);
        cancellationToken.ThrowIfCancellationRequested();
        dbContext.Patients.Remove(patient);
        await Task.CompletedTask;
    }
}
