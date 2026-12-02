using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class DoctorLicenseAlreadyExistsException(string licenseNumber, System.Exception? innerException = null)
    : DomainException(
        $"A doctor with CRM license number '{licenseNumber}' already exists.",
        "DOCTOR_LICENSE_ALREADY_EXISTS",
        (int)HttpStatusCode.Conflict,
        innerException);
