using BuildingBlocks.Abstraction.CustomExceptions.Domain;
using HealthSync.Patients.Domain.Entities;

namespace HealthSync.Patients.Domain.Exceptions;

public sealed class PatientEmailAlreadyExistsException(string email)
    : EntityAlreadyExistsException(
        typeof(Patient),
        email,
        $"A patient with email '{email}' already exists.");
