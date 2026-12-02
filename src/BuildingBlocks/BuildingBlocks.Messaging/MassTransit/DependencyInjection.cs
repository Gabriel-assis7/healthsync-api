using System.Reflection;
using BuildingBlocks.Messaging.Configuration;
using MassTransit;
using MassTransit.Logging;
using MassTransit.Monitoring;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging.MassTransit;

public static class DependencyInjection
{
    public static IServiceCollection AddHealthSyncMassTransit(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator> configureRegistration,
        params Assembly[] consumerAssemblies)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(configureRegistration);
        ArgumentNullException.ThrowIfNull(consumerAssemblies);

        services.AddOpenTelemetry()
            .WithTracing(tracing =>
                tracing.AddSource(DiagnosticHeaders.DefaultListenerName))
            .WithMetrics(metrics =>
                metrics.AddMeter(InstrumentationOptions.MeterName));

        services.AddMassTransit(x =>
        {
            x.SetKebabCaseEndpointNameFormatter();
            x.AddConsumers(consumerAssemblies);

            configureRegistration(x);

            x.UsingRabbitMq((context, cfg) =>
            {
                var options = configuration
                    .GetSection("RabbitMQ")
                    .Get<RabbitMQOptions>()
                    ?? throw new InvalidOperationException(
                        "RabbitMQ configuration is missing.");

                cfg.Host(
                    options.Host,
                    (ushort)options.Port,
                    options.VirtualHost,
                    h =>
                    {
                        h.Username(options.Username);
                        h.Password(options.Password);
                    });

                cfg.AutoStart = true;

                cfg.UseInstrumentation();
                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
