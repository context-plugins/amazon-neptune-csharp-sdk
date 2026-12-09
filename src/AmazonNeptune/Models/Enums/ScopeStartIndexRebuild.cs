using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ScopeStartIndexRebuild>))]
public sealed class ScopeStartIndexRebuild : OpenStringEnum<ScopeStartIndexRebuild>
{
    private ScopeStartIndexRebuild(string value) : base(value)
    {
    }

    public static readonly ScopeStartIndexRebuild All = new("ALL");

    public static readonly ScopeStartIndexRebuild Quads = new("QUADS");

    public static readonly ScopeStartIndexRebuild Dictionaries = new("DICTIONARIES");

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
