using System.Diagnostics;
using Serilog.Core;
using Serilog.Events;

namespace BuildingBlocks.Logging

{
    internal sealed class TraceContextEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var activity = Activity.Current;
            var traceId = activity is null
                ? string.Empty
                : activity.TraceId == default ? activity.Id ?? string.Empty : activity.TraceId.ToString();

            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("TraceId", traceId));
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("SpanId", activity?.SpanId.ToString() ?? string.Empty));
        }
    }
}
