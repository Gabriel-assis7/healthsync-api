using FluentValidation;
using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Application.Contracts;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.GetList;

public sealed class GetAppointmentsHandler(
    IAppointmentRepository appointmentRepository,
    IValidator<GetAppointmentsQuery> validator)
{
    public async Task<IReadOnlyList<AppointmentResponse>> HandleAsync(GetAppointmentsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        await validator.ValidateAndThrowAsync(query, cancellationToken);
        var appointments = await appointmentRepository.GetAllAsync(
            query.PatientId, query.DoctorId, query.Status,
            query.From?.ToUniversalTime(), query.To?.ToUniversalTime(), cancellationToken);
        return appointments.Select(AppointmentResponse.From).ToArray();
    }
}
