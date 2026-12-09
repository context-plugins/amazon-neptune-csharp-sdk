using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The scope of the rebuild operation that was requested. See Scope for possible values: ALL, QUADS, or DICTIONARIES.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeStartIndexRebuildOutput>))]
public sealed class ScopeStartIndexRebuildOutput : OpenStringEnum<ScopeStartIndexRebuildOutput>
{
    private ScopeStartIndexRebuildOutput(string value) : base(value)
    {
    }

    public static readonly ScopeStartIndexRebuildOutput All = new("ALL");

    public static readonly ScopeStartIndexRebuildOutput Quads = new("QUADS");

    public static readonly ScopeStartIndexRebuildOutput Dictionaries = new("DICTIONARIES");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onQuads,
        Func<TResult> onDictionaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Quads => onQuads(),
            _ when this == Dictionaries => onDictionaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onQuads, Action onDictionaries, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Quads) onQuads();
        else if (this == Dictionaries) onDictionaries();
        else otherwise(Value);
    }
}
