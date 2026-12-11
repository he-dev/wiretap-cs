using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Serilog.Core;
using Serilog.Events;

namespace Wiretap.Extensions.Serilog.Core;

public sealed class ObservableSink : ILogEventSink, IObservable<LogEvent>
{
    // meta: AsyncLocal keeps subscriptions separate between awaits (async contexts).
    // meta: The ImmutableList lets an inner scope add a fork without changing the outer scope’s list.
    private readonly AsyncLocal<ImmutableList<Subscription>?> _subscriptions = new();

    private ImmutableList<Subscription> Subscriptions
    {
        get => _subscriptions.Value ?? ImmutableList<Subscription>.Empty;
        set => _subscriptions.Value = value;
    }

    // note: Hides this method to use a more descriptive name.
    public IDisposable Subscribe(IObserver<LogEvent> observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        var subscriptions = Subscriptions;
        if (subscriptions.Any(subscription => ReferenceEquals(subscription.Observer, observer)))
        {
            throw new InvalidOperationException($"Observer {observer.GetType().Name} is already subscribed.");
        }

        var registration = new Subscription(observer, registration =>
        {
            Subscriptions = Subscriptions.Remove(registration, ReferenceEqualityComparer.Instance);
        });

        // core: Process subscription by inner first.
        Subscriptions = subscriptions.Insert(0, registration);
        return registration;
    }

    public void Emit(LogEvent logEvent)
    {
        foreach (var subscription in Subscriptions)
        {
            subscription.Observer?.OnNext(logEvent);
        }
    }

    private sealed class Subscription(IObserver<LogEvent> observer, Action<Subscription> unsubscribe) : IDisposable
    {
        private IObserver<LogEvent>? _observer = observer;

        public IObserver<LogEvent>? Observer => Volatile.Read(ref _observer);

        public void Dispose()
        {
            Volatile.Write(ref _observer, null);
            unsubscribe(this);
        }
    }
}