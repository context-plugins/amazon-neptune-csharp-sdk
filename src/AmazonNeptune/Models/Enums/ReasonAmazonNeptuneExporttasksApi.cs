using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The reason for the conflict exception.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonAmazonNeptuneExporttasksApi>))]
public sealed class ReasonAmazonNeptuneExporttasksApi : OpenStringEnum<ReasonAmazonNeptuneExporttasksApi>
{
    private ReasonAmazonNeptuneExporttasksApi(string value) : base(value)
    {
    }

    public static readonly ReasonAmazonNeptuneExporttasksApi ConcurrentModification = new("CONCURRENT_MODIFICATION");

    public TResult Match<TResult>(Func<TResult> onConcurrentModification, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConcurrentModification => onConcurrentModification(),
            _ => otherwise(Value)
        };

    public void Match(Action onConcurrentModification, Action<string> otherwise)
    {
        if (this == ConcurrentModification) onConcurrentModification();
        else otherwise(Value);
    }
}
