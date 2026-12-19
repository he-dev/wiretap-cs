using Serilog;
using Serilog.Events;
using Wiretap.Extensions.Serilog.Core;
using Wiretap.Extensions.Serilog.Util;

namespace Wiretap.Extensions.Serilog.Test.Core;

public class ObservableSinkTests
{
    [Fact]
    public void AllowsIndependentSubscriptionsForTheSameObserver()
    {
        var sink = new ObservableSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();
        using var first = sink.SubscribeBuffer(out var buffer);
        using (sink.Subscribe(buffer))
        {
            logger.Information("Both");
        }

        logger.Information("First only");

        Assert.Equal(["Both", "Both", "First only"], buffer.Select(e => e.RenderMessage()));
    }

    [Fact]
    public async Task CapturesEventsFromAnExistingWorkerOnlyWhileSubscribed()
    {
        var sink = new ObservableSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var worker = Task.Run(async () =>
        {
            await start.Task;
            logger.Information("During");
        });

        using var subscription = sink.SubscribeBuffer(out var buffer);
        start.SetResult();
        await worker;
        subscription.Dispose();
        logger.Information("After");

        Assert.Equal("During", Assert.Single(buffer).RenderMessage());
    }

    [Fact]
    public void DeliversConcurrentEventsOneAtATimePerSubscription()
    {
        var sink = new ObservableSink();
        using var logger = new LoggerConfiguration().WriteTo.Sink(sink).CreateLogger();
        var observer = new CountingObserver();
        using var subscription = sink.Subscribe(observer);

        Parallel.For(0, 1000, _ => logger.Information("Event"));

        Assert.Equal(1000, observer.Count);
        Assert.False(observer.Overlapped);
    }

    private sealed class CountingObserver : IObserver<LogEvent>
    {
        private int _active;

        public int Count { get; private set; }
        public bool Overlapped { get; private set; }

        public void OnNext(LogEvent value)
        {
            if (Interlocked.Increment(ref _active) > 1)
            {
                Overlapped = true;
            }

            Thread.Yield();
            Count++;
            Interlocked.Decrement(ref _active);
        }

        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }
}
