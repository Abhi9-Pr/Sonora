using System.Diagnostics;
using Serilog.Core;
using Serilog.Events;

namespace Sonora.Api.Logging;

public sealed class TraceIdEnricher : ILogEventEnricher
{
    public const string PropertyName = "TraceId";

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var traceId = Activity.Current?.TraceId.ToString();
        if (string.IsNullOrWhiteSpace(traceId))
        {
            return;
        }

        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(PropertyName, traceId));
    }
}
