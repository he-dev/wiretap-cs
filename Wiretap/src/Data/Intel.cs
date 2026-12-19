using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Wiretap.Data;

/// <summary>Tracks durations overall and by optional outcome label.</summary>
public class Intel
{
    private readonly Lock _lock = new();
    private readonly Dictionary<string, Welford> _labels = new(StringComparer.OrdinalIgnoreCase);
    private Welford _total;

    public Welford Total
    {
        get
        {
            lock (_lock)
            {
                return _total;
            }
        }
    }

    /// <summary>Returns a snapshot for a previously recorded label.</summary>
    public Welford this[string label]
    {
        get
        {
            lock (_lock)
            {
                return _labels[label];
            }
        }
    }

    /// <summary>Returns the label's count relative to another label or to the total.</summary>
    public double? Ratio(string label, string? relativeTo = null)
    {
        // Both counts must describe the same set of measurements.
        lock (_lock)
        {
            var count = _labels[label].Count;
            var relativeCount = relativeTo is null ? _total.Count : _labels[relativeTo].Count;
            return relativeCount == 0 ? null : (double)count / relativeCount;
        }
    }

    public Sample Measure() => new(this);

    public void CountItem(string? label, double durationMs)
    {
        lock (_lock)
        {
            _total += durationMs;
            if (label is not null)
            {
                _labels[label] = _labels.GetValueOrDefault(label) + durationMs;
            }
        }
    }

    /// <summary>Records the elapsed time on disposal, even when the measured operation throws.</summary>
    public sealed class Sample(Intel intel) : IDisposable
    {
        private readonly Lock _lock = new();
        private readonly long _startedAt = Stopwatch.GetTimestamp();
        private string? _label;
        private bool _disposed;

        public void CountAs(string label)
        {
            lock (_lock)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                ArgumentNullException.ThrowIfNull(label);

                if (_label is not null)
                {
                    throw new InvalidOperationException($"This sample has already been classified as '{_label}'.");
                }

                _label = label;
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
                intel.CountItem(_label, Stopwatch.GetElapsedTime(_startedAt).TotalMilliseconds);
            }
        }
    }
}
