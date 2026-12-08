using BuildingBlocks.Abstraction.Persistence.EntityFramework;
using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using HealthSync.Appointments.Application.Abstractions;
using HealthSync.Appointments.Infrastructure.Persistence;
using HealthSync.Appointments.Infrastructure.Persistence.Repositories;
using BuildingBlocks.Messaging.MassTransit;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using HealthSync.Appointments.Infrastructure.Persistence.Services;
using HealthSync.Appointments.Infrastructure.Messaging.Services;

namespace HealthSync.Appointments.Infrastructure;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddAppointmentsInfrastructure(
        this IHostApplicationBuilder builder,
        string connectionStringName = "AppointmentsDb")
    {
        var services = builder.Services;
        var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{connectionStringName}' is not configured.");

        services.AddSingleton<IConnectionStringProvider>(
            new ConnectionStringProvider(connectionString));
        services.AddDbContextPool<AppointmentDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<IConnectionStringProvider>().Value));

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentAvailabilityChecker, AppointmentAvailabilityChecker>();
        services.AddScoped<IPatientReadModelService, PatientReadModelService>();
        services.AddScoped(provider =>
            new EfUnitOfWork(provider.GetRequiredService<AppointmentDbContext>()));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork>());
        services.AddScoped<IEfUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork>());

        builder.Services.AddHealthSyncMassTransit(
            builder.Configuration,
            x =>
        {
            // https://masstransit.massient.com/configuration/middleware/outbox#bus-outbox-options
            x.AddEntityFrameworkOutbox<AppointmentDbContext>(o =>
            {
                o.UsePostgres();

                o.UseBusOutbox(options =>
                {
                    options.MessageDeliveryLimit = 100;
                    options.MessageDeliveryTimeout = TimeSpan.FromSeconds(45);
                });
            });

            //TODO: something

            // https://masstransit.massient.com/configuration/middleware/outbox#configure-receive-endpoints
            x.AddConfigureEndpointsCallback((context, _, cfg) =>
            {
                cfg.UseEntityFrameworkOutbox<AppointmentDbContext>(context);

                cfg.UseDelayedRedelivery(r =>
                    r.Intervals(
                        TimeSpan.FromMinutes(5),
                        TimeSpan.FromMinutes(15),
                        TimeSpan.FromMinutes(30)));

                cfg.UseMessageRetry(r => r.Immediate(5));
            });
        },
            Assembly.GetExecutingAssembly());

        return builder;
    }
}
