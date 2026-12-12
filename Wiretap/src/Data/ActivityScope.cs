using System;
using System.Diagnostics;

namespace Wiretap.Core;

public sealed class ActivityScope(IDisposable? scope, Activity? activity) : IDisposable
{
    private Stopwatch Stopwatch { get; } = Stopwatch.StartNew();

    public TimeSpan Elapsed => Stopwatch.Elapsed;

    public void Dispose()
    {
        Stopwatch.Stop();
        activity?.Dispose();
        scope?.Dispose();
    }
}