using BuildingBlocks.Abstraction.CustomExceptions.Domain;
using HealthSync.Doctors.Domain.Entities;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class DoctorEmailAlreadyExistsException(string email)
    : EntityAlreadyExistsException(typeof(Doctor), email, $"A doctor with email '{email}' already exists.");
