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
using Microsoft.Extensions.DependencyInjection;

namespace HealthSync.Doctors.Application;

public static class DoctorsServiceCollectionExtensions
{
    public static IServiceCollection AddDoctorsApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateDoctorHandler>();
        services.AddScoped<IValidator<CreateDoctorRequest>, CreateDoctorValidator>();

        services.AddScoped<GetAllDoctorsHandler>();
        services.AddScoped<GetDoctorByIdHandler>();
        services.AddScoped<IValidator<GetDoctorByIdRequest>, GetDoctorByIdValidator>();

        services.AddScoped<UpdateDoctorHandler>();
        services.AddScoped<IValidator<UpdateDoctorRequest>, UpdateDoctorValidator>();

        services.AddScoped<ActivateDoctorHandler>();
        services.AddScoped<IValidator<ActivateDoctorRequest>, ActivateDoctorValidator>();
        services.AddScoped<DeactivateDoctorHandler>();
        services.AddScoped<IValidator<DeactivateDoctorRequest>, DeactivateDoctorValidator>();

        services.AddScoped<SearchDoctorsHandler>();
        services.AddScoped<IValidator<SearchDoctorsRequest>, SearchDoctorsValidator>();
        services.AddScoped<GetDoctorsBySpecialtyHandler>();
        services.AddScoped<IValidator<GetDoctorsBySpecialtyRequest>, GetDoctorsBySpecialtyValidator>();

        services.AddScoped<SetDoctorAvailabilityHandler>();
        services.AddScoped<IValidator<SetDoctorAvailabilityRequest>, SetDoctorAvailabilityValidator>();
        services.AddScoped<UpdateDoctorAvailabilityHandler>();
        services.AddScoped<IValidator<UpdateDoctorAvailabilityRequest>, UpdateDoctorAvailabilityValidator>();
        services.AddScoped<GetDoctorAvailabilityHandler>();
        services.AddScoped<IValidator<GetDoctorAvailabilityRequest>, GetDoctorAvailabilityValidator>();
        return services;
    }
}
