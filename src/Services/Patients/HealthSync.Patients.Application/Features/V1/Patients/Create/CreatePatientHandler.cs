using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Application.Contracts;
using HealthSync.Patients.Domain.Entities;
using MassTransit;
using HealthSync.Patients.Domain.Exceptions;

namespace HealthSync.Patients.Application.Features.V1.Patients.Create;

public class CreatePatientHandler(
    IPatientRepository patientRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<CreatePatientRequest> validator)
{
    private readonly IPatientRepository _patientRepository = patientRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint = publishEndpoint;
    private readonly IValidator<CreatePatientRequest> _validator = validator;

    public async Task<PatientResponse> HandleAsync(
        CreatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _patientRepository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            throw new PatientEmailAlreadyExistsException(email);
        }

        var cpf = request.Cpf.Trim();
        if (await _patientRepository.GetByCpfAsync(cpf, cancellationToken) is not null)
        {
            throw new PatientCpfAlreadyExistsException(cpf);
        }

        var patient = GetPatientData(request);

        return await CreatePatientHandlerAsync(patient, cancellationToken);
    }

    private async Task<PatientResponse> CreatePatientHandlerAsync(
        Patient patient,
        CancellationToken cancellationToken)
    {
        await AddPatientAsync(patient, cancellationToken);
        await PublishPatientCreatedAsync(patient, cancellationToken);
        await SaveChangesAsync(cancellationToken);

        return PatientResponse.From(patient);
    }

    private Task AddPatientAsync(Patient patient, CancellationToken cancellationToken)
    {
        return _patientRepository.AddAsync(patient, cancellationToken);
    }

    private Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private Task PublishPatientCreatedAsync(Patient patient, CancellationToken cancellationToken) => _publishEndpoint.Publish(
            new PatientCreated(
                patient.Id,
                patient.FirstName,
                patient.LastName,
                patient.Email,
                patient.PhoneNumber),
            cancellationToken);

    private static Patient GetPatientData(CreatePatientRequest request)
    {
        return new Patient(
            request.FirstName,
            request.MiddleName,
            request.LastName,
            request.DateOfBirth,
            request.Gender,
            request.Email.Trim().ToLowerInvariant(),
            request.Cpf.Trim(),
            request.PhoneNumber,
            request.Address,
            request.City,
            request.State,
            request.ZipCode
        );
    }
}
