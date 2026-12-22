using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Wiretap.Data;

/// <summary>Preserves the original names so each can be formatted independently.</summary>
public readonly record struct Code(ImmutableArray<string> Names)
{
    public string Pascal => string.Concat(Names);

    public string Kebab => string.Join("-", Names.Select(JsonNamingPolicy.KebabCaseLower.ConvertName));

    public string Snake => string.Join("_", Names.Select(JsonNamingPolicy.SnakeCaseLower.ConvertName));

    public Code With(string name)
    {
        return new Code(Names.Add(name));
    }

    public Code With<T>()
    {
        return With(typeof(T).Name);
    }

    public Code WithCaller([CallerMemberName] string caller = "")
    {
        return With(caller);
    }

    public static implicit operator string(Code code) => code.Pascal;

    public override string ToString() => Pascal;
}

/// <summary>Starts a code with the name of <typeparamref name="T"/>.</summary>
public static class Code<T>
{
    private static readonly Code Origin = new([typeof(T).Name]);

    public static string Pascal => Origin.Pascal;
    public static string Kebab => Origin.Kebab;
    public static string Snake => Origin.Snake;

    public static Code With(string name)
    {
        return Origin.With(name);
    }

    public static Code With<TName>()
    {
        return Origin.With<TName>();
    }

    public static Code WithCaller([CallerMemberName] string caller = "")
    {
        return Origin.With(caller);
    }
}
