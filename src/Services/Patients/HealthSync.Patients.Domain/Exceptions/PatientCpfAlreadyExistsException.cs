using BuildingBlocks.Abstraction.CustomExceptions.Domain;
using HealthSync.Patients.Domain.Entities;

namespace HealthSync.Patients.Domain.Exceptions;

public sealed class PatientCpfAlreadyExistsException(string cpf)
    : EntityAlreadyExistsException(
        typeof(Patient),
        cpf,
        $"A patient with CPF '{cpf}' already exists.");
