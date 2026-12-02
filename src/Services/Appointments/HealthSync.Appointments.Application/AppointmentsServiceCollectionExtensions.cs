using HealthSync.Appointments.Application.Features.V1.Appointments.Cancel;
using HealthSync.Appointments.Application.Features.V1.Appointments.Create;

using HealthSync.Appointments.Application.Features.V1.Appointments.GetById;
using HealthSync.Appointments.Application.Features.V1.Appointments.GetList;
using HealthSync.Appointments.Application.Features.V1.Appointments.Update;
using HealthSync.Appointments.Application.Features.V1.Appointments.Complete;
using HealthSync.Appointments.Application.Features.V1.Appointments.CheckAvailability;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace HealthSync.Appointments.Application;

public static class AppointmentsServiceCollectionExtensions
{
    public static IServiceCollection AddAppointmentsApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateAppointmentHandler>();
        services.AddScoped<GetAppointmentByIdHandler>();
        services.AddScoped<GetAppointmentsHandler>();
        services.AddScoped<UpdateAppointmentHandler>();
        services.AddScoped<CancelAppointmentHandler>();
        services.AddScoped<CompleteAppointmentHandler>();
        services.AddScoped<CheckAppointmentAvailabilityHandler>();

        services.AddScoped<IValidator<CreateAppointmentRequest>, CreateAppointmentValidator>();
        services.AddScoped<IValidator<GetAppointmentsQuery>, GetAppointmentsValidator>();
        services.AddScoped<IValidator<UpdateAppointmentRequest>, UpdateAppointmentValidator>();
        services.AddScoped<IValidator<CancelAppointmentCommand>, CancelAppointmentValidator>();
        services.AddScoped<IValidator<CompleteAppointmentCommand>, CompleteAppointmentValidator>();
        services.AddScoped<IValidator<CheckAppointmentAvailabilityRequest>, CheckAppointmentAvailabilityValidator>();

        return services;
    }
}
