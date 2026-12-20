namespace Wiretap.Data;

/// <summary>Maps linear position zero to the current position and wraps at the given capacity.</summary>
/// <param name="capacity">The number of positions in the cycle. Must be positive.</param>
public sealed class CircularIndex(int capacity) : IIndex
{
    public int Current { get; private set; }

    public int Next()
    {
        Current = FromLinear(1);
        return Current;
    }

    public int FromLinear(int index)
    {
        return (int)(((long)Current + index) % capacity);
    }
}
