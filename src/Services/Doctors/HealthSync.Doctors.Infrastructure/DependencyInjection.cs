using BuildingBlocks.Abstraction.Persistence.EntityFramework;
using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using HealthSync.Doctors.Application.Abstractions;
using HealthSync.Doctors.Infrastructure.Messaging.Services;
using HealthSync.Doctors.Infrastructure.Persistence;
using HealthSync.Doctors.Infrastructure.Persistence.Repositories;
using BuildingBlocks.Messaging.MassTransit;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using IUnitOfWork = BuildingBlocks.Abstraction.Persistence.UnitOfWork.IUnitOfWork;

namespace HealthSync.Doctors.Infrastructure;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddDoctorsInfrastructure(
        this IHostApplicationBuilder builder,
        string connectionStringName = "DoctorsDb")
    {
        var services = builder.Services;
        var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{connectionStringName}' is not configured.");

        services.AddSingleton<IConnectionStringProvider>(
            new ConnectionStringProvider(connectionString));
        services.AddDbContextPool<DoctorDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<IConnectionStringProvider>().Value));

        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped(provider =>
            new EfUnitOfWork(provider.GetRequiredService<DoctorDbContext>()));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork>());
        services.AddScoped<IEfUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork>());
        services.AddScoped<IPatientReadModelService, PatientReadModelService>();

        builder.Services.AddHealthSyncMassTransit(
            builder.Configuration,
            x =>
        {
            // https://masstransit.massient.com/configuration/middleware/outbox#bus-outbox-options
            x.AddEntityFrameworkOutbox<DoctorDbContext>(o =>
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
                cfg.UseEntityFrameworkOutbox<DoctorDbContext>(context);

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
