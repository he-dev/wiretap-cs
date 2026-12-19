using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Serilog.Events;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Records log events in memory, retaining the newest events when capacity is limited.</summary>
public class LogEventBuffer(Capacity capacity) : IObserver<LogEvent>, IEnumerable<LogEvent>
{
    private readonly Queue<LogEvent> _events = new();
    private readonly Lock _lock = new();

    public LogEventBuffer() : this(Capacity.Unlimited) { }

    public void OnNext(LogEvent logEvent)
    {
        lock (_lock)
        {
            if (!capacity.Available(_events.Count))
            {
                _events.Dequeue();
            }

            _events.Enqueue(logEvent);
        }
    }

    public void OnCompleted() { }

    public void OnError(Exception error) { }

    public IEnumerator<LogEvent> GetEnumerator()
    {
        lock (_lock)
        {
            return ((IEnumerable<LogEvent>)[.. _events]).GetEnumerator();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
