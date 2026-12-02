using FluentValidation;
using HealthSync.Appointments.Application.Features.V1.Appointments.Cancel;
using HealthSync.Appointments.Application.Features.V1.Appointments.CheckAvailability;
using HealthSync.Appointments.Application.Features.V1.Appointments.Complete;
using HealthSync.Appointments.Application.Features.V1.Appointments.Create;
using HealthSync.Appointments.Application.Features.V1.Appointments.GetById;
using HealthSync.Appointments.Application.Features.V1.Appointments.GetList;
using HealthSync.Appointments.Application.Features.V1.Appointments.Update;
using HealthSync.Appointments.Domain.Entities;
using HealthSync.Appointments.Domain.Exceptions;

namespace HealthSync.Appointments.Api.Endpoints;

public static class AppointmentEndpoints
{
    private const string Route = "/api/v1/appointments";

    public static IEndpointRouteBuilder MapAppointmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var appointments = endpoints.MapGroup(Route);
        appointments.MapPost("/", CreateAsync).WithName("CreateAppointment");
        appointments.MapGet("/", GetAllAsync).WithName("GetAppointments");
        appointments.MapPost("/availability", CheckAvailabilityAsync).WithName("CheckAppointmentAvailability");
        appointments.MapGet("/{id:guid}", GetByIdAsync).WithName("GetAppointmentById");
        appointments.MapPut("/{id:guid}", UpdateAsync).WithName("UpdateAppointment");
        appointments.MapPost("/{id:guid}/cancel", CancelAsync).WithName("CancelAppointment");
        appointments.MapPost("/{id:guid}/complete", CompleteAsync).WithName("CompleteAppointment");
        appointments.MapDelete("/{id:guid}", DeleteAsync).WithName("DeleteAppointment");
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(CreateAppointmentRequest request, CreateAppointmentHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await handler.HandleAsync(request, cancellationToken);
            return Results.Created($"{Route}/{appointment.Id}", appointment);
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (InvalidAppointmentDateException exception) { return Results.BadRequest(new { exception.Message }); }
        catch (InvalidAppointmentParticipantException exception) { return Results.BadRequest(new { exception.Message }); }
        catch (DoctorUnavailableException exception) { return Results.Conflict(new { exception.Message }); }
    }

    private static async Task<IResult> GetAllAsync(
        Guid? patientId,
        Guid? doctorId,
        Appointment.AppointmentStatus? status,
        DateTimeOffset? from,
        DateTimeOffset? to,
        GetAppointmentsHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await handler.HandleAsync(
                new GetAppointmentsQuery(patientId, doctorId, status, from, to), cancellationToken));
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> GetByIdAsync(Guid id, GetAppointmentByIdHandler handler, CancellationToken cancellationToken)
    {
        var appointment = await handler.HandleAsync(new GetAppointmentByIdQuery(id), cancellationToken);
        return appointment is null ? Results.NotFound() : Results.Ok(appointment);
    }

    private static async Task<IResult> UpdateAsync(Guid id, UpdateAppointmentRequest request, UpdateAppointmentHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await handler.HandleAsync(id, request, cancellationToken);
            return appointment is null ? Results.NotFound() : Results.Ok(appointment);
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (AppointmentAlreadyCancelledException exception) { return Results.Conflict(new { exception.Message }); }
        catch (AppointmentAlreadyCompletedException exception) { return Results.Conflict(new { exception.Message }); }
        catch (InvalidAppointmentDateException exception) { return Results.BadRequest(new { exception.Message }); }
        catch (DoctorUnavailableException exception) { return Results.Conflict(new { exception.Message }); }
    }

    private static async Task<IResult> CancelAsync(Guid id, CancelAppointmentHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await handler.HandleAsync(new CancelAppointmentCommand(id), cancellationToken);
            return appointment is null ? Results.NotFound() : Results.Ok(appointment);
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (AppointmentAlreadyCancelledException exception) { return Results.Conflict(new { exception.Message }); }
        catch (AppointmentAlreadyCompletedException exception) { return Results.Conflict(new { exception.Message }); }
    }

    private static async Task<IResult> CompleteAsync(Guid id, CompleteAppointmentHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await handler.HandleAsync(new CompleteAppointmentCommand(id), cancellationToken);
            return appointment is null ? Results.NotFound() : Results.Ok(appointment);
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (AppointmentAlreadyCancelledException exception) { return Results.Conflict(new { exception.Message }); }
        catch (AppointmentAlreadyCompletedException exception) { return Results.Conflict(new { exception.Message }); }
        catch (AppointmentNotCompletableException exception) { return Results.Conflict(new { exception.Message }); }
    }

    private static async Task<IResult> CheckAvailabilityAsync(CheckAppointmentAvailabilityRequest request, CheckAppointmentAvailabilityHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(request, cancellationToken)); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (DoctorUnavailableException exception) { return Results.Conflict(new { exception.Message, IsAvailable = false }); }
    }

    private static async Task<IResult> DeleteAsync(Guid id, CancelAppointmentHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await handler.HandleAsync(new CancelAppointmentCommand(id), cancellationToken);
            return appointment is null ? Results.NotFound() : Results.NoContent();
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (AppointmentAlreadyCancelledException exception) { return Results.Conflict(new { exception.Message }); }
        catch (AppointmentAlreadyCompletedException exception) { return Results.Conflict(new { exception.Message }); }
    }

    private static IResult ValidationProblem(ValidationException exception) => Results.ValidationProblem(
        exception.Errors.GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray()));
}
