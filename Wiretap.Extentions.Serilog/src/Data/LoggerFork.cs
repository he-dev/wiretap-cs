using System;
using Serilog;
using Serilog.Events;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Forks logging into the specified logger.</summary>
public sealed class LoggerFork(ILogger logger) : IObserver<LogEvent>
{
    public void OnNext(LogEvent logEvent) => logger.Write(logEvent);
    public void OnCompleted() { }
    public void OnError(Exception error) { }
}