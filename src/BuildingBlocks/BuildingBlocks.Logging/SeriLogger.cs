using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace BuildingBlocks.Logging;

public static class SeriLogger
{
    private const string LogLevelSectionPath = "Serilog:MinimumLevel";

    public static IHostBuilder UseHealthSyncSerilog(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, loggerConfiguration) =>
        {
            loggerConfiguration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.With<TraceContextEnricher>()
                .Enrich.With<LogCategoryEnricher>();

            MapOptions(
                context.Configuration,
                loggerConfiguration,
                context.HostingEnvironment);
        });
    }

    private static void MapOptions(
        IConfiguration configuration,
        LoggerConfiguration loggerConfiguration,
        IHostEnvironment environment)
    {
        var logLevels = configuration.GetSection(LogLevelSectionPath);

        loggerConfiguration
            .MinimumLevel.Is(ParseLogLevel(logLevels["Default"]))
            .Enrich.WithProperty("Application", environment.ApplicationName)
            .Enrich.WithProperty("Environment", environment.EnvironmentName)
            .WriteTo.Console(outputTemplate:
                "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{LogLevel}] {Key} TraceId={TraceId} SpanId={SpanId}: {Message:lj}{NewLine}{Exception}");

        foreach (var level in logLevels.GetChildren())
        {
            if (!string.Equals(level.Key, "Default", StringComparison.OrdinalIgnoreCase))
            {
                loggerConfiguration.MinimumLevel.Override(
                    level.Key,
                    ParseLogLevel(level.Value));
            }
        }
    }

    private static LogEventLevel ParseLogLevel(string? level)
    {
        return Enum.TryParse<LogEventLevel>(level, out var logEventLevel)
            ? logEventLevel
            : LogEventLevel.Information;
    }
}
