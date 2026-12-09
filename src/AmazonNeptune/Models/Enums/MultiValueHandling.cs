using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// Specifies how to handle properties that have multiple values. Can be either TO_LIST to export all values as a list, or PICK_FIRST to export the first value encountered. If not specified, the default value is PICK_FIRST.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MultiValueHandling>))]
public sealed class MultiValueHandling : OpenStringEnum<MultiValueHandling>
{
    private MultiValueHandling(string value) : base(value)
    {
    }

    public static readonly MultiValueHandling ToList = new("TO_LIST");

    public static readonly MultiValueHandling PickFirst = new("PICK_FIRST");

    public TResult Match<TResult>(Func<TResult> onToList, Func<TResult> onPickFirst, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ToList => onToList(),
            _ when this == PickFirst => onPickFirst(),
            _ => otherwise(Value)
        };

    public void Match(Action onToList, Action onPickFirst, Action<string> otherwise)
    {
        if (this == ToList) onToList();
        else if (this == PickFirst) onPickFirst();
        else otherwise(Value);
    }
}
