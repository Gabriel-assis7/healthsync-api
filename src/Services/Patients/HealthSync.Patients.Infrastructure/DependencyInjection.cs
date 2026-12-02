using BuildingBlocks.Abstraction.Persistence.EntityFramework;
using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using HealthSync.Patients.Application.Abstractions;
using HealthSync.Patients.Infrastructure.Persistence;
using HealthSync.Patients.Infrastructure.Persistence.Repositories;
using BuildingBlocks.Messaging.MassTransit;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace HealthSync.Patients.Infrastructure;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddPatientsInfrastructure(
        this IHostApplicationBuilder builder,
        string connectionStringName = "PatientsDb")
    {
        var services = builder.Services;
        var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{connectionStringName}' is not configured.");

        services.AddSingleton<IConnectionStringProvider>(
            new ConnectionStringProvider(connectionString));
        services.AddDbContextPool<PatientDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<IConnectionStringProvider>().Value));

        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped(provider =>
            new EfUnitOfWork(provider.GetRequiredService<PatientDbContext>()));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork>());
        services.AddScoped<IEfUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork>());

        services.AddHealthSyncMassTransit(
            builder.Configuration,
            x =>
            {
                // https://masstransit.massient.com/configuration/middleware/outbox#bus-outbox-options
                x.AddEntityFrameworkOutbox<PatientDbContext>(o =>
                {
                    o.UsePostgres();

                    o.UseBusOutbox(options =>
                    {
                        options.MessageDeliveryLimit = 100;
                        options.MessageDeliveryTimeout = TimeSpan.FromSeconds(45);
                    });
                });

                // https://masstransit.massient.com/configuration/middleware/outbox#configure-receive-endpoints
                x.AddConfigureEndpointsCallback((context, _, cfg) =>
                {
                    cfg.UseEntityFrameworkOutbox<PatientDbContext>(context);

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
