using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Application.Contracts;
using HealthSync.Doctors.Domain.Entities;
using HealthSync.Doctors.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Create;

public class CreateDoctorHandler(
    IDoctorRepository doctorRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<CreateDoctorRequest> validator)
{
    private readonly IDoctorRepository _doctorRepository = doctorRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint = publishEndpoint;
    private readonly IValidator<CreateDoctorRequest> _validator = validator;

    public async Task<DoctorResponse> HandleAsync(
        CreateDoctorRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _doctorRepository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            throw new DoctorEmailAlreadyExistsException(email);
        }

        var licenseNumber = request.LicenseNumber.Trim().ToUpperInvariant();
        if (await _doctorRepository.GetByLicenseNumberAsync(licenseNumber, cancellationToken) is not null)
        {
            throw new DoctorLicenseAlreadyExistsException(licenseNumber);
        }

        var doctor = GetDoctorData(request);

        return await CreateDoctorHandlerAsync(doctor, cancellationToken);
    }

    private async Task<DoctorResponse> CreateDoctorHandlerAsync(
        Doctor doctor,
        CancellationToken cancellationToken)
    {
        await AddDoctorAsync(doctor, cancellationToken);
        await PublishDoctorCreatedAsync(doctor, cancellationToken);
        await SaveChangesAsync(cancellationToken);

        return DoctorResponse.From(doctor);
    }

    private Task AddDoctorAsync(Doctor doctor, CancellationToken cancellationToken)
    {
        return _doctorRepository.AddAsync(doctor, cancellationToken);
    }

    private Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private Task PublishDoctorCreatedAsync(Doctor doctor, CancellationToken cancellationToken) => _publishEndpoint.Publish(
            new DoctorCreated(
                doctor.Id,
                doctor.FirstName,
                doctor.LastName,
                doctor.Email,
                doctor.Specialty,
                doctor.LicenseNumber,
                doctor.PhoneNumber)
            {
                AggregateVersion = doctor.AggregateVersion
            },
            cancellationToken);

    private static Doctor GetDoctorData(CreateDoctorRequest request)
    {
        return new Doctor(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            request.Email.Trim().ToLowerInvariant(),
            request.PhoneNumber.Trim(),
            request.Specialty.Trim(),
            request.LicenseNumber.Trim().ToUpperInvariant(),
            request.ClinicAddress.Trim(),
            true,
            DateTime.UtcNow,
            null
        );
    }
}
