using BuildingBlocks.Abstraction.Domain.Aggregates;
using HealthSync.Appointments.Domain.Exceptions;

namespace HealthSync.Appointments.Domain.Entities;

public sealed partial class Appointment : AggregateRoot<Guid>
{
    private Appointment() : base(Guid.Empty)
    {
    }

    public Appointment(Guid patientId, Guid doctorId, DateTimeOffset startAt, DateTimeOffset endAt)
        : base(Guid.NewGuid())
    {
        PatientId = patientId;
        DoctorId = doctorId;
        StartAt = startAt;
        EndAt = endAt;
        Status = AppointmentStatus.Scheduled;
    }

    public Guid PatientId { get; private set; }
    public Guid DoctorId { get; private set; }
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public AppointmentStatus Status { get; private set; }

    public void UpdateSchedule(Guid doctorId, DateTimeOffset startAt, DateTimeOffset endAt)
    {
        if (Status == AppointmentStatus.Cancelled)
            throw new AppointmentAlreadyCancelledException(Id);
        if (Status == AppointmentStatus.Completed)
            throw new AppointmentAlreadyCompletedException(Id);

        DoctorId = doctorId;
        StartAt = startAt;
        EndAt = endAt;
        IncrementAggregateVersion();
    }

    public void Cancel()
    {
        if (Status == AppointmentStatus.Cancelled)
            throw new AppointmentAlreadyCancelledException(Id);
        if (Status == AppointmentStatus.Completed)
            throw new AppointmentAlreadyCompletedException(Id);
        Status = AppointmentStatus.Cancelled;
        IncrementAggregateVersion();
    }

    public void Complete()
    {
        if (Status == AppointmentStatus.Cancelled)
            throw new AppointmentAlreadyCancelledException(Id);
        if (Status == AppointmentStatus.Completed)
            throw new AppointmentAlreadyCompletedException(Id);
        if (EndAt > DateTimeOffset.UtcNow)
            throw new AppointmentNotCompletableException(Id);
        Status = AppointmentStatus.Completed;
        IncrementAggregateVersion();
    }
}
