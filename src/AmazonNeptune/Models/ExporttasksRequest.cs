using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record ExporttasksRequest
{
    /// <summary>
    /// The source graph identifier of the export task.
    /// </summary>
    [JsonPropertyName("graphIdentifier")]
    public required string GraphIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role that will allow data to be exported to the destination.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the export task.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatVariantVurjyk Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 URI where data will be exported to.
    /// </summary>
    [JsonPropertyName("destination")]
    public required string Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The KMS key identifier of the export task.
    /// </summary>
    [JsonPropertyName("kmsKeyIdentifier")]
    public required string KmsKeyIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parquet type of the export task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parquetType")]
    public ParquetTypeVariantVtecyg? ParquetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exportFilter")]
    public ExportFilter? ExportFilter { get; init; }

    /// <summary>
    /// Tags to be applied to the export task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExporttasksRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GraphIdentifier.ValueEquals(other.GraphIdentifier)
            && RoleArn.ValueEquals(other.RoleArn)
            && Format.ValueEquals(other.Format)
            && Destination.ValueEquals(other.Destination)
            && KmsKeyIdentifier.ValueEquals(other.KmsKeyIdentifier)
            && ParquetType.ValueEquals(other.ParquetType)
            && ExportFilter.ValueEquals(other.ExportFilter)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GraphIdentifier);
        hash.AddValue(RoleArn);
        hash.AddValue(Format);
        hash.AddValue(Destination);
        hash.AddValue(KmsKeyIdentifier);
        hash.AddValue(ParquetType);
        hash.AddValue(ExportFilter);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
