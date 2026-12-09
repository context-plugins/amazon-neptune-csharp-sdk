using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The format of the export task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatVariantVurjyk>))]
public sealed class FormatVariantVurjyk : OpenStringEnum<FormatVariantVurjyk>
{
    private FormatVariantVurjyk(string value) : base(value)
    {
    }

    public static readonly FormatVariantVurjyk Parquet = new("PARQUET");

    public static readonly FormatVariantVurjyk Csv = new("CSV");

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
