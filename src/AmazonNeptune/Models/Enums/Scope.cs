using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The scope of the rebuild operation. See Scope for possible values: ALL, QUADS, or DICTIONARIES.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope All = new("ALL");

    public static readonly Scope Quads = new("QUADS");

    public static readonly Scope Dictionaries = new("DICTIONARIES");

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
