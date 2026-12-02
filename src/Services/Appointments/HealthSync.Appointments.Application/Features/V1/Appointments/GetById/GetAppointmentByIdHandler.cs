using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Application.Contracts;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.GetById;

public sealed class GetAppointmentByIdHandler(IAppointmentRepository appointmentRepository)
{
    public async Task<AppointmentResponse?> HandleAsync(GetAppointmentByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.Id == Guid.Empty)
            return null;
        var appointment = await appointmentRepository.GetByIdAsync(query.Id, cancellationToken);
        return appointment is null ? null : AppointmentResponse.From(appointment);
    }
}
