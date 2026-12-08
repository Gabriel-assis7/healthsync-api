using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Update;

public sealed class UpdateDoctorHandler(
    IDoctorRepository doctorRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<UpdateDoctorRequest> validator)
{
    public async Task<DoctorResponse> HandleAsync(UpdateDoctorRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var doctor = await doctorRepository.GetByIdAsync(request.DoctorId, cancellationToken)
            ?? throw new DoctorNotFoundException(request.DoctorId);

        var email = request.Email.Trim().ToLowerInvariant();
        var emailOwner = await doctorRepository.GetByEmailAsync(email, cancellationToken);
        if (emailOwner is not null && emailOwner.Id != doctor.Id)
            throw new DoctorEmailAlreadyExistsException(email);

        var license = request.LicenseNumber.Trim().ToUpperInvariant();
        var licenseOwner = await doctorRepository.GetByLicenseNumberAsync(license, cancellationToken);
        if (licenseOwner is not null && licenseOwner.Id != doctor.Id)
            throw new DoctorLicenseAlreadyExistsException(license);

        doctor.UpdateDetails(
            request.FirstName.Trim(), request.LastName.Trim(),
            email, request.PhoneNumber.Trim(), request.Specialty.Trim(), license,
            request.ClinicAddress.Trim());

        await doctorRepository.UpdateAsync(doctor, cancellationToken);
        await publishEndpoint.Publish(new DoctorUpdated(
            doctor.Id, doctor.FirstName, doctor.LastName, doctor.Email,
            doctor.Specialty, doctor.LicenseNumber, doctor.PhoneNumber)
        {
            AggregateVersion = doctor.AggregateVersion
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return DoctorResponse.From(doctor);
    }
}
