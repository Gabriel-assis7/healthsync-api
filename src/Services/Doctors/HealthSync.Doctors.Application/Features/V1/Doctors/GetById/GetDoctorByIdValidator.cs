using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.GetById;

public sealed class GetDoctorByIdValidator : AbstractValidator<GetDoctorByIdRequest>
{
    public GetDoctorByIdValidator() => RuleFor(request => request.DoctorId).NotEmpty();
}
