using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Serilog.Events;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Forks logging into an in-memory collection.</summary>
public class InMemoryFork : IObserver<LogEvent>, IEnumerable<LogEvent>
{
    private ConcurrentQueue<LogEvent> Queue { get; } = new();
    public void OnNext(LogEvent logEvent) => Queue.Enqueue(logEvent);
    public void OnCompleted() { }
    public void OnError(Exception error) { }
    public IEnumerator<LogEvent> GetEnumerator() => Queue.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)Queue).GetEnumerator();
}