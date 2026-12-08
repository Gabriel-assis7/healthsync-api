using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using FluentValidation;
using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Application.Contracts;
using HealthSync.Patients.Domain.Exceptions;
using MassTransit;

namespace HealthSync.Patients.Application.Features.V1.Patients.Update;

public sealed class UpdatePatientHandler(
    IPatientRepository patientRepository,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IValidator<UpdatePatientRequest> validator)
{
    public async Task<PatientResponse> HandleAsync(
        UpdatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var patient = await patientRepository.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new PatientNotFoundException(request.PatientId);
        var email = request.Email.Trim().ToLowerInvariant();
        var emailOwner = await patientRepository.GetByEmailAsync(email, cancellationToken);
        if (emailOwner is not null && emailOwner.Id != patient.Id)
        {
            throw new PatientEmailAlreadyExistsException(email);
        }

        var cpf = request.Cpf.Trim();
        var cpfOwner = await patientRepository.GetByCpfAsync(cpf, cancellationToken);
        if (cpfOwner is not null && cpfOwner.Id != patient.Id)
        {
            throw new PatientCpfAlreadyExistsException(cpf);
        }

        patient.UpdateDetails(
            request.FirstName.Trim(),
            request.MiddleName.Trim(),
            request.LastName.Trim(),
            request.DateOfBirth,
            request.Gender.Trim(),
            email,
            cpf,
            request.PhoneNumber.Trim(),
            request.Address.Trim(),
            request.City.Trim(),
            request.State.Trim().ToUpperInvariant(),
            request.ZipCode.Trim());

        await patientRepository.UpdateAsync(patient, cancellationToken);
        await publishEndpoint.Publish(
            new PatientUpdated(
                patient.Id,
                patient.FirstName,
                patient.LastName,
                patient.Email,
                patient.PhoneNumber)
            {
                AggregateVersion = patient.AggregateVersion,
                IsActive = patient.IsActive
            },
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return PatientResponse.From(patient);
    }
}
