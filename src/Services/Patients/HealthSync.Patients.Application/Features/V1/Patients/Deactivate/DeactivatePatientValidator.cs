using FluentValidation;

namespace HealthSync.Patients.Application.Features.V1.Patients.Deactivate;

public sealed class DeactivatePatientValidator : AbstractValidator<DeactivatePatientRequest>
{
    public DeactivatePatientValidator()
    {
        RuleFor(request => request.PatientId).NotEmpty();
    }
}
