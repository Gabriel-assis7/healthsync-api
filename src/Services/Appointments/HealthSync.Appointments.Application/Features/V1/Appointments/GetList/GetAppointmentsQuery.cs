using HealthSync.Appointments.Domain.Entities;

namespace HealthSync.Appointments.Application.Features.V1.Appointments.GetList;

public sealed record GetAppointmentsQuery(
    Guid? PatientId = null,
    Guid? DoctorId = null,
    Appointment.AppointmentStatus? Status = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null);
