using FluentValidation;

namespace HealthSync.Patients.Application.Features.V1.Patients.GetById;

public sealed class GetPatientByIdValidator : AbstractValidator<GetPatientByIdRequest>
{
    public GetPatientByIdValidator()
    {
        RuleFor(request => request.PatientId).NotEmpty();
    }
}
