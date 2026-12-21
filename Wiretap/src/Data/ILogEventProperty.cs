namespace Wiretap.Data;

/// <summary>Pairs a structured log property with the value supplied for its matching placeholder.</summary>
public interface ILogEventProperty
{
    string Name { get; }

    object? Value { get; }
}
