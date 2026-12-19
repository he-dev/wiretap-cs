using System;

namespace Wiretap.Data;

/// <summary>Represents an immutable snapshot of duration statistics in milliseconds.</summary>
public readonly record struct Welford
{
    private double M2 { get; init; }

    public long Count { get; private init; }
    public double DurationMs { get; private init; }
    public double MeanMs { get; private init; }

    public double? Variance => Count < 2 ? null : M2 / (Count - 1);
    public double? StdDev => Variance is { } variance ? Math.Sqrt(variance) : null;

    /// <summary>Returns samples per measured millisecond, excluding gaps between samples.</summary>
    public double ThroughputMs => DurationMs > 0 ? Count / DurationMs : 0;

    public static Welford operator +(Welford previous, double durationMs)
    {
        var count = previous.Count + 1;
        var delta = durationMs - previous.MeanMs;
        var mean = previous.MeanMs + delta / count;

        return new Welford
        {
            Count = count,
            DurationMs = previous.DurationMs + durationMs,
            MeanMs = mean,
            M2 = previous.M2 + delta * (durationMs - mean)
        };
    }
}
