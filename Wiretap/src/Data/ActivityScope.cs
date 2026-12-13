using System;
using System.Diagnostics;

namespace Wiretap.Data;

/// <summary>
/// Creates a new <see cref="ActivityScope"/>.
/// </summary>
/// <param name="scope"></param>
/// <param name="activity">Optional. <c>null</c> when <see cref="Activity"/> belongs to someone else.</param>
public sealed class ActivityScope(string about, IDisposable? scope, Activity? activity) : IDisposable
{
    private Stopwatch Stopwatch { get; } = Stopwatch.StartNew();

    public string About => about;

    public TimeSpan Elapsed => Stopwatch.Elapsed;

    public long ElapsedMs => (long)Stopwatch.Elapsed.TotalMilliseconds;

    public void Dispose()
    {
        Stopwatch.Stop();
        activity?.Dispose();
        scope?.Dispose();
    }
}