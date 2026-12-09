using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The parquet type of the export task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParquetTypeVariantVtecyg>))]
public sealed class ParquetTypeVariantVtecyg : OpenStringEnum<ParquetTypeVariantVtecyg>
{
    private ParquetTypeVariantVtecyg(string value) : base(value)
    {
    }

    public static readonly ParquetTypeVariantVtecyg Columnar = new("COLUMNAR");

    public TResult Match<TResult>(Func<TResult> onColumnar, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Columnar => onColumnar(),
            _ => otherwise(Value)
        };

    public void Match(Action onColumnar, Action<string> otherwise)
    {
        if (this == Columnar) onColumnar();
        else otherwise(Value);
    }
}
