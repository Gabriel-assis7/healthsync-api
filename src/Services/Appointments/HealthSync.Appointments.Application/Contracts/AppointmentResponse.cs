using HealthSync.Appointments.Domain.Entities;

namespace HealthSync.Appointments.Application.Contracts;

public sealed record AppointmentResponse(
    Guid Id,
    Guid PatientId,
    Guid DoctorId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    Appointment.AppointmentStatus Status)
{
    public static AppointmentResponse From(Appointment appointment) => new(
        appointment.Id,
        appointment.PatientId,
        appointment.DoctorId,
        appointment.StartAt,
        appointment.EndAt,
        appointment.Status);
}
