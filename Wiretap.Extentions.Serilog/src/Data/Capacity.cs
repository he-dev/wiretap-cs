using System;

namespace Wiretap.Extensions.Serilog.Data;

/// <summary>Specifies the maximum value of a container. The default is unlimited.</summary>
public readonly record struct Capacity
{
    public int Value { get; }

    private Capacity(int value) => Value = value;

    public static Capacity Unlimited => default;

    public static Capacity Max(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        return new Capacity(value);
    }

    internal bool Available(int value) => this == Unlimited || value < Value;
}