using BuildingBlocks.Logging.Constants;
using Serilog.Core;
using Serilog.Events;

namespace BuildingBlocks.Logging
{
    internal sealed class LogCategoryEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var sourceContext = logEvent.Properties.TryGetValue("SourceContext", out var source)
                ? source.ToString().Trim('"')
                : string.Empty;

            var key = LogCategories.System;

            if (sourceContext.StartsWith("MassTransit", StringComparison.OrdinalIgnoreCase)
                || sourceContext.Contains(".Messaging", StringComparison.OrdinalIgnoreCase))
            {
                key = LogCategories.Messaging;
            }
            else if (sourceContext.Contains(".Diagnostics", StringComparison.OrdinalIgnoreCase))
            {
                key = LogCategories.Diagnostics;
            }
            else if (sourceContext.Contains(".Middleware", StringComparison.OrdinalIgnoreCase))
            {
                key = LogCategories.Middleware;
            }
            else if (sourceContext.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase)
                || sourceContext.Contains(".Persistence", StringComparison.OrdinalIgnoreCase))
            {
                key = LogCategories.Persistence;
            }
            else if (sourceContext.Contains(".Endpoints", StringComparison.OrdinalIgnoreCase))
            {
                key = LogCategories.Endpoints;
            }

            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Key", key));
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("LogLevel", logEvent.Level.ToString()));
        }
    }
}
