using FluentValidation;
using HealthSync.Patients.Application.Features.V1.Patients.Activate;
using HealthSync.Patients.Application.Features.V1.Patients.Create;
using HealthSync.Patients.Application.Features.V1.Patients.Deactivate;
using HealthSync.Patients.Application.Features.V1.Patients.GetAll;
using HealthSync.Patients.Application.Features.V1.Patients.GetById;
using HealthSync.Patients.Application.Features.V1.Patients.Update;
using HealthSync.Patients.Domain.Exceptions;

namespace HealthSync.Patients.Api.Endpoints;

public static class PatientEndpoints
{
    private const string Route = "/api/v1/patients";

    public static IEndpointRouteBuilder MapPatientEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var patients = endpoints.MapGroup(Route);
        patients.MapPost("/", CreateAsync).WithName("CreatePatient");
        patients.MapGet("/", GetAllAsync).WithName("GetAllPatients");
        patients.MapGet("/{id:guid}", GetByIdAsync).WithName("GetPatientById");
        patients.MapPut("/{id:guid}", UpdateAsync).WithName("UpdatePatient");
        patients.MapPost("/{id:guid}/activate", ActivateAsync).WithName("ActivatePatient");
        patients.MapPost("/{id:guid}/deactivate", DeactivateAsync).WithName("DeactivatePatient");
        patients.MapDelete("/{id:guid}", DeleteAsync).WithName("DeletePatient");
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(
        CreatePatientRequest request,
        CreatePatientHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var patient = await handler.HandleAsync(request, cancellationToken);
            return Results.Created($"{Route}/{patient.PatientId}", patient);
        }
        catch (PatientEmailAlreadyExistsException exception)
        {
            return Results.Conflict(new { exception.Message });
        }
        catch (PatientCpfAlreadyExistsException exception)
        {
            return Results.Conflict(new { exception.Message });
        }
        catch (ValidationException exception)
        {
            return ValidationProblem(exception);
        }
        catch (InvalidPatientException exception)
        {
            return Results.BadRequest(new { exception.Message });
        }
    }

    private static async Task<IResult> GetAllAsync(
        GetAllPatientsHandler handler,
        CancellationToken cancellationToken)
    {
        var patients = await handler.HandleAsync(cancellationToken);
        return Results.Ok(patients);
    }

    private static async Task<IResult> GetByIdAsync(
        Guid id,
        GetPatientByIdHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await handler.HandleAsync(new GetPatientByIdRequest(id), cancellationToken));
        }
        catch (PatientNotFoundException exception)
        {
            return Results.NotFound(new { exception.Message });
        }
        catch (ValidationException exception)
        {
            return ValidationProblem(exception);
        }
    }

    private static async Task<IResult> UpdateAsync(
        Guid id,
        UpdatePatientRequest request,
        UpdatePatientHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var patient = await handler.HandleAsync(request with { PatientId = id }, cancellationToken);
            return Results.Ok(patient);
        }
        catch (PatientNotFoundException exception)
        {
            return Results.NotFound(new { exception.Message });
        }
        catch (PatientEmailAlreadyExistsException exception)
        {
            return Results.Conflict(new { exception.Message });
        }
        catch (PatientCpfAlreadyExistsException exception)
        {
            return Results.Conflict(new { exception.Message });
        }
        catch (ValidationException exception)
        {
            return ValidationProblem(exception);
        }
    }

    private static async Task<IResult> ActivateAsync(
        Guid id,
        ActivatePatientHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await handler.HandleAsync(new ActivatePatientRequest(id), cancellationToken));
        }
        catch (PatientNotFoundException exception)
        {
            return Results.NotFound(new { exception.Message });
        }
        catch (ValidationException exception)
        {
            return ValidationProblem(exception);
        }
    }

    private static async Task<IResult> DeactivateAsync(
        Guid id,
        DeactivatePatientHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await handler.HandleAsync(new DeactivatePatientRequest(id), cancellationToken));
        }
        catch (PatientNotFoundException exception)
        {
            return Results.NotFound(new { exception.Message });
        }
        catch (ValidationException exception)
        {
            return ValidationProblem(exception);
        }
    }

    private static async Task<IResult> DeleteAsync(
        Guid id,
        DeactivatePatientHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            await handler.HandleAsync(new DeactivatePatientRequest(id), cancellationToken);
            return Results.NoContent();
        }
        catch (PatientNotFoundException exception)
        {
            return Results.NotFound(new { exception.Message });
        }
        catch (ValidationException exception)
        {
            return ValidationProblem(exception);
        }
    }

    private static IResult ValidationProblem(ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());
        return Results.ValidationProblem(errors);
    }
}
