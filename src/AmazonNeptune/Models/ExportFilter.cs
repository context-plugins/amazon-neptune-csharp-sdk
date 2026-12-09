using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ExportFilter
{
    /// <summary>
    /// Used to specify filters on a per-label basis for vertices. This allows you to control which vertex labels and properties are included in the export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vertexFilter")]
    public IReadOnlyDictionary<string, ExportFilterElement>? VertexFilter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Used to specify filters on a per-label basis for edges. This allows you to control which edge labels and properties are included in the export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edgeFilter")]
    public IReadOnlyDictionary<string, ExportFilterElement>? EdgeFilter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VertexFilter.ValueEquals(other.VertexFilter)
            && EdgeFilter.ValueEquals(other.EdgeFilter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VertexFilter);
        hash.AddValue(EdgeFilter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
