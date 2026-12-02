using FluentValidation;
using HealthSync.Doctors.Application.Features.V1.Doctors.Activate;
using HealthSync.Doctors.Application.Features.V1.Doctors.Availability;
using HealthSync.Doctors.Application.Features.V1.Doctors.Create;
using HealthSync.Doctors.Application.Features.V1.Doctors.Deactivate;
using HealthSync.Doctors.Application.Features.V1.Doctors.GetAll;
using HealthSync.Doctors.Application.Features.V1.Doctors.GetById;
using HealthSync.Doctors.Application.Features.V1.Doctors.GetBySpecialty;
using HealthSync.Doctors.Application.Features.V1.Doctors.Search;
using HealthSync.Doctors.Application.Features.V1.Doctors.Update;
using HealthSync.Doctors.Domain.Exceptions;

namespace HealthSync.Doctors.Api.Endpoints;

public static class DoctorEndpoints
{
    private const string Route = "/api/v1/doctors";

    public static IEndpointRouteBuilder MapDoctorEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var doctors = endpoints.MapGroup(Route);
        doctors.MapPost("/", CreateAsync).WithName("CreateDoctor");
        doctors.MapGet("/", GetAllAsync).WithName("GetAllDoctors");
        doctors.MapGet("/search", SearchAsync).WithName("SearchDoctors");
        doctors.MapGet("/specialty/{specialty}", GetBySpecialtyAsync).WithName("GetDoctorsBySpecialty");
        doctors.MapGet("/{id:guid}", GetByIdAsync).WithName("GetDoctorById");
        doctors.MapPut("/{id:guid}", UpdateAsync).WithName("UpdateDoctor");
        doctors.MapPost("/{id:guid}/activate", ActivateAsync).WithName("ActivateDoctor");
        doctors.MapPost("/{id:guid}/deactivate", DeactivateAsync).WithName("DeactivateDoctor");
        doctors.MapDelete("/{id:guid}", DeleteAsync).WithName("DeleteDoctor");
        doctors.MapPost("/{id:guid}/availability", SetAvailabilityAsync).WithName("SetDoctorAvailability");
        doctors.MapPut("/{id:guid}/availability/{availabilityId:guid}", UpdateAvailabilityAsync).WithName("UpdateDoctorAvailability");
        doctors.MapGet("/{id:guid}/availability", GetAvailabilityAsync).WithName("GetDoctorAvailability");
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(CreateDoctorRequest request, CreateDoctorHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await handler.HandleAsync(request, cancellationToken);
            return Results.Created($"{Route}/{doctor.DoctorId}", doctor);
        }
        catch (ValidationException exception) { return ValidationProblem(exception); }
        catch (DoctorEmailAlreadyExistsException exception) { return Results.Conflict(new { exception.Message }); }
        catch (DoctorLicenseAlreadyExistsException exception) { return Results.Conflict(new { exception.Message }); }
    }

    private static async Task<IResult> GetAllAsync(GetAllDoctorsHandler handler, CancellationToken cancellationToken) =>
        Results.Ok(await handler.HandleAsync(cancellationToken));

    private static async Task<IResult> SearchAsync(string query, SearchDoctorsHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(new SearchDoctorsRequest(query), cancellationToken)); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> GetBySpecialtyAsync(string specialty, GetDoctorsBySpecialtyHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(new GetDoctorsBySpecialtyRequest(specialty), cancellationToken)); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> GetByIdAsync(Guid id, GetDoctorByIdHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(new GetDoctorByIdRequest(id), cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> UpdateAsync(Guid id, UpdateDoctorRequest request, UpdateDoctorHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(request with { DoctorId = id }, cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (DoctorEmailAlreadyExistsException exception) { return Results.Conflict(new { exception.Message }); }
        catch (DoctorLicenseAlreadyExistsException exception) { return Results.Conflict(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> ActivateAsync(Guid id, ActivateDoctorHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(new ActivateDoctorRequest(id), cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> DeactivateAsync(Guid id, DeactivateDoctorHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(new DeactivateDoctorRequest(id), cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (DoctorAlreadyInactiveException exception) { return Results.Conflict(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> DeleteAsync(Guid id, DeactivateDoctorHandler handler, CancellationToken cancellationToken)
    {
        try
        {
            await handler.HandleAsync(new DeactivateDoctorRequest(id), cancellationToken);
            return Results.NoContent();
        }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (DoctorAlreadyInactiveException exception) { return Results.Conflict(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> SetAvailabilityAsync(Guid id, SetDoctorAvailabilityRequest request, SetDoctorAvailabilityHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Created($"{Route}/{id}/availability", await handler.HandleAsync(request with { DoctorId = id }, cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (DoctorAlreadyInactiveException exception) { return Results.Conflict(new { exception.Message }); }
        catch (InvalidDoctorValueException exception) { return Results.BadRequest(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> UpdateAvailabilityAsync(Guid id, Guid availabilityId, UpdateDoctorAvailabilityRequest request, UpdateDoctorAvailabilityHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(request with { DoctorId = id, AvailabilityId = availabilityId }, cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (DoctorAvailabilityNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (DoctorAlreadyInactiveException exception) { return Results.Conflict(new { exception.Message }); }
        catch (InvalidDoctorValueException exception) { return Results.BadRequest(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static async Task<IResult> GetAvailabilityAsync(Guid id, GetDoctorAvailabilityHandler handler, CancellationToken cancellationToken)
    {
        try { return Results.Ok(await handler.HandleAsync(new GetDoctorAvailabilityRequest(id), cancellationToken)); }
        catch (DoctorNotFoundException exception) { return Results.NotFound(new { exception.Message }); }
        catch (ValidationException exception) { return ValidationProblem(exception); }
    }

    private static IResult ValidationProblem(ValidationException exception) => Results.ValidationProblem(
        exception.Errors.GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray()));
}
