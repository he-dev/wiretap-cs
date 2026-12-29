using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Wiretap.Data;

/// <summary>Preserves the original names so each can be formatted independently.</summary>
public readonly record struct Code(ImmutableArray<string> Names)
{
    public string Dot => string.Join(".", Names);

    public string Pascal => string.Concat(Names);

    public string Kebab => string.Join("-", Names.Select(JsonNamingPolicy.KebabCaseLower.ConvertName));

    public string Snake => string.Join("_", Names.Select(JsonNamingPolicy.SnakeCaseLower.ConvertName));

    public static Code Empty => new Code(ImmutableArray<string>.Empty);

    public Code With(string name) => new(Names.Add(name));

    public static Code Of<T>() => new Code([typeof(T).Name]);

    /// <summary>
    /// Creates a new instance of <see cref="Code"/> that carries the type and the caller member name like <c>Type.Member</c>
    /// </summary>
    public static Code CallerOf<T>([CallerMemberName] string caller = "") => new Code([typeof(T).Name, caller]);

    public Code WithCaller([CallerMemberName] string caller = "") => With(caller);

    public static implicit operator string(Code code) => code.Dot;

    public override string ToString() => Dot;
}
