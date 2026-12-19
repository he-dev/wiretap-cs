using System;
using System.Collections.Immutable;
using System.Threading;
using Serilog.Core;
using Serilog.Events;

namespace Wiretap.Extensions.Serilog.Core;

public sealed class ObservableSink : ILogEventSink, IObservable<LogEvent>
{
    // Emit can traverse a stable snapshot without holding the registry lock across callbacks.
    private readonly Lock _lock = new();
    private volatile ImmutableList<Subscription> _subscriptions = ImmutableList<Subscription>.Empty;

    public IDisposable Subscribe(IObserver<LogEvent> observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        var subscription = new Subscription(observer, Unsubscribe);
        lock (_lock)
        {
            _subscriptions = _subscriptions.Insert(0, subscription);
        }

        return subscription;
    }

    private void Unsubscribe(Subscription subscription)
    {
        lock (_lock)
        {
            _subscriptions = _subscriptions.Remove(subscription);
        }
    }

    public void Emit(LogEvent logEvent)
    {
        foreach (var subscription in _subscriptions)
        {
            // Rx.NET requires each OnNext call to return before the next one begins
            // on the same subscription. Serilog can call Emit from multiple threads,
            // so we lock per subscription to prevent those calls from overlapping.
            // The lock is reentrant, so it still allows nested calls if an observer logs.
            // https://introtorx.com/chapters/scheduling-and-threading#rx-threads-and-concurrency
            // https://github.com/serilog/serilog/wiki/Developing-a-sink#threading
            lock (subscription.SyncRoot)
            {
                subscription.Observer?.OnNext(logEvent);
            }
        }
    }

    private sealed class Subscription(IObserver<LogEvent> observer, Action<Subscription> unsubscribe) : IDisposable
    {
        private IObserver<LogEvent>? _observer = observer;

        public Lock SyncRoot { get; } = new();

        public IObserver<LogEvent>? Observer => Volatile.Read(ref _observer);

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _observer, null) is not null)
            {
                unsubscribe(this);
            }
        }
    }
}
