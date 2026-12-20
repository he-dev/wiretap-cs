namespace Wiretap.Data;

public sealed class LinearIndex : IIndex
{
    public int Current { get; private set; }

    public int Next()
    {
        return ++Current;
    }

    public int FromLinear(int index)
    {
        return index;
    }
}
