using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The format of the cancelled export task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Parquet = new("PARQUET");

    public static readonly Format Csv = new("CSV");

    public TResult Match<TResult>(Func<TResult> onParquet, Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Parquet => onParquet(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onParquet, Action onCsv, Action<string> otherwise)
    {
        if (this == Parquet) onParquet();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
