using FluentValidation;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.GetList;

public sealed class GetAppointmentsValidator : AbstractValidator<GetAppointmentsQuery>
{
    public GetAppointmentsValidator()
    {
        RuleFor(query => query.PatientId).Must(id => !id.HasValue || id.Value != Guid.Empty);
        RuleFor(query => query.DoctorId).Must(id => !id.HasValue || id.Value != Guid.Empty);
        RuleFor(query => query).Must(query => !query.From.HasValue || !query.To.HasValue || query.From <= query.To)
            .WithMessage("The from filter must be earlier than or equal to the to filter.");
    }
}
