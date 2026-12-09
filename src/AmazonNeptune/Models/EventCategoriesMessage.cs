using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record EventCategoriesMessage
{
    /// <summary>
    /// A list of EventCategoriesMap data types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategoriesMapList")]
    public IReadOnlyList<EventCategoriesMap>? EventCategoriesMapList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventCategoriesMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventCategoriesMapList.ValueEquals(other.EventCategoriesMapList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventCategoriesMapList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
