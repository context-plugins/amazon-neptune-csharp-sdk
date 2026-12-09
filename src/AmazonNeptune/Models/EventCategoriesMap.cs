using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record EventCategoriesMap
{
    /// <summary>
    /// The source type that the returned categories belong to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public string? SourceType { get; init; }

    /// <summary>
    /// The event categories for the specified source type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategories")]
    public IReadOnlyList<string>? EventCategories { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventCategoriesMap? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceType.ValueEquals(other.SourceType)
            && EventCategories.ValueEquals(other.EventCategories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceType);
        hash.AddValue(EventCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
