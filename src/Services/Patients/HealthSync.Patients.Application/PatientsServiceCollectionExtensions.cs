using FluentValidation;
using HealthSync.Patients.Application.Features.V1.Patients.Activate;
using HealthSync.Patients.Application.Features.V1.Patients.Create;
using HealthSync.Patients.Application.Features.V1.Patients.Deactivate;
using HealthSync.Patients.Application.Features.V1.Patients.GetAll;
using HealthSync.Patients.Application.Features.V1.Patients.GetById;
using HealthSync.Patients.Application.Features.V1.Patients.Update;
using Microsoft.Extensions.DependencyInjection;

namespace HealthSync.Patients.Application;

public static class PatientsServiceCollectionExtensions
{
    public static IServiceCollection AddPatientsApplication(this IServiceCollection services)
    {
        services.AddScoped<CreatePatientHandler>();
        services.AddScoped<IValidator<CreatePatientRequest>, CreatePatientValidator>();

        services.AddScoped<GetAllPatientsHandler>();
        services.AddScoped<GetPatientByIdHandler>();
        services.AddScoped<IValidator<GetPatientByIdRequest>, GetPatientByIdValidator>();

        services.AddScoped<UpdatePatientHandler>();
        services.AddScoped<IValidator<UpdatePatientRequest>, UpdatePatientValidator>();

        services.AddScoped<ActivatePatientHandler>();
        services.AddScoped<IValidator<ActivatePatientRequest>, ActivatePatientValidator>();

        services.AddScoped<DeactivatePatientHandler>();
        services.AddScoped<IValidator<DeactivatePatientRequest>, DeactivatePatientValidator>();
        return services;
    }
}
