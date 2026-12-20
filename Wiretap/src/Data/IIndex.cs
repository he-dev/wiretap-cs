namespace Wiretap.Data;

/// <summary>Maps positions in a linear sequence to positions in its backing storage.</summary>
public interface IIndex
{
    int Current { get; }

    /// <summary>Advances the index and returns its new position.</summary>
    int Next();

    /// <summary>Returns the storage position for a zero-based linear index without advancing.</summary>
    int FromLinear(int index);
}
