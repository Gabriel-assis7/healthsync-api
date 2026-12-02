using FluentValidation;

namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed class GetDoctorAvailabilityValidator : AbstractValidator<GetDoctorAvailabilityRequest>
{
    public GetDoctorAvailabilityValidator() => RuleFor(request => request.DoctorId).NotEmpty();
}
