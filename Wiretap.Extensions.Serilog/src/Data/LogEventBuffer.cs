using System;
using System.Collections;
using System.Collections.Generic;
using Serilog.Events;
using Wiretap.Data;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Records log events in memory, retaining the newest events when capacity is limited.</summary>
/// <remarks>
/// Use one ObservableSink subscription per buffer. It delivers events sequentially,
/// so writes need no additional lock. Inspect the buffer only after recording has
/// finished, including any callbacks still in progress. This allows enumeration
/// to read the retained events directly without taking a snapshot.
/// </remarks>
public class LogEventBuffer(Capacity capacity) : IObserver<LogEvent>, IReadOnlyList<LogEvent>
{
    private readonly List<LogEvent> _events = new(capacity.Value);
    private readonly IIndex _index = capacity == Capacity.Unlimited
        ? new LinearIndex()
        : new CircularIndex(capacity.Value);

    public LogEventBuffer() : this(Capacity.Unlimited) { }

    public int Count => _events.Count;

    /// <summary>Returns the event at the specified position, starting with the oldest retained event.</summary>
    public LogEvent this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);

            return _events[_index.FromLinear(index)];
        }
    }

    public void OnNext(LogEvent logEvent)
    {
        if (capacity.Available(Count))
        {
            _events.Add(logEvent);
        }
        else
        {
            _events[_index.Current] = logEvent;
            _index.Next();
        }
    }

    public void OnCompleted() { }

    public void OnError(Exception error) { }

    public IEnumerator<LogEvent> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
        {
            yield return this[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
