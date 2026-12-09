using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ValidStorageOptions
{
    /// <summary>
    /// Not applicable. In Neptune the storage type is managed at the DB Cluster level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// Not applicable. In Neptune the storage type is managed at the DB Cluster level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageSize")]
    public IReadOnlyList<RangeModel>? StorageSize { get; init; }

    /// <summary>
    /// Not applicable. In Neptune the storage type is managed at the DB Cluster level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedIops")]
    public IReadOnlyList<RangeModel>? ProvisionedIops { get; init; }

    /// <summary>
    /// Not applicable. In Neptune the storage type is managed at the DB Cluster level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IopsToStorageRatio")]
    public IReadOnlyList<DoubleRange>? IopsToStorageRatio { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidStorageOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageType.ValueEquals(other.StorageType)
            && StorageSize.ValueEquals(other.StorageSize)
            && ProvisionedIops.ValueEquals(other.ProvisionedIops)
            && IopsToStorageRatio.ValueEquals(other.IopsToStorageRatio)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageType);
        hash.AddValue(StorageSize);
        hash.AddValue(ProvisionedIops);
        hash.AddValue(IopsToStorageRatio);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
