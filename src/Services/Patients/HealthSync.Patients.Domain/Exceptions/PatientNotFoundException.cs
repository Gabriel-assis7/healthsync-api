using BuildingBlocks.Abstraction.CustomExceptions.Domain;
using HealthSync.Patients.Domain.Entities;

namespace HealthSync.Patients.Domain.Exceptions;

public sealed class PatientNotFoundException(Guid patientId)
    : EntityNotFoundException(typeof(Patient), patientId);
