using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The parquet type of the cancelled export task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParquetType>))]
public sealed class ParquetType : OpenStringEnum<ParquetType>
{
    private ParquetType(string value) : base(value)
    {
    }

    public static readonly ParquetType Columnar = new("COLUMNAR");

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
