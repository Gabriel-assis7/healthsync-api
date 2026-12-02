using FluentValidation;

namespace HealthSync.Patients.Application.Features.V1.Patients.Activate;

public sealed class ActivatePatientValidator : AbstractValidator<ActivatePatientRequest>
{
    public ActivatePatientValidator()
    {
        RuleFor(request => request.PatientId).NotEmpty();
    }
}
