using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record PropertygraphSummary
{
    /// <summary>
    /// The number of nodes in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numNodes")]
    public int? NumNodes { get; init; }

    /// <summary>
    /// The number of edges in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numEdges")]
    public int? NumEdges { get; init; }

    /// <summary>
    /// The number of distinct node labels in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numNodeLabels")]
    public int? NumNodeLabels { get; init; }

    /// <summary>
    /// The number of distinct edge labels in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numEdgeLabels")]
    public int? NumEdgeLabels { get; init; }

    /// <summary>
    /// A list of the distinct node labels in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeLabels")]
    public IReadOnlyList<string>? NodeLabels { get; init; }

    /// <summary>
    /// A list of the distinct edge labels in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edgeLabels")]
    public IReadOnlyList<string>? EdgeLabels { get; init; }

    /// <summary>
    /// A list of the distinct node properties in the graph, along with the count of nodes where each property is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numNodeProperties")]
    public int? NumNodeProperties { get; init; }

    /// <summary>
    /// The number of distinct edge properties in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numEdgeProperties")]
    public int? NumEdgeProperties { get; init; }

    /// <summary>
    /// The number of distinct node properties in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeProperties")]
    public IReadOnlyList<int>? NodeProperties { get; init; }

    /// <summary>
    /// A list of the distinct edge properties in the graph, along with the count of edges where each property is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edgeProperties")]
    public IReadOnlyList<int>? EdgeProperties { get; init; }

    /// <summary>
    /// The total number of usages of all node properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalNodePropertyValues")]
    public int? TotalNodePropertyValues { get; init; }

    /// <summary>
    /// The total number of usages of all edge properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalEdgePropertyValues")]
    public int? TotalEdgePropertyValues { get; init; }

    /// <summary>
    /// This field is only present when the requested mode is DETAILED. It contains a list of node structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeStructures")]
    public IReadOnlyList<NeptuneDbNodeStructure>? NodeStructures { get; init; }

    /// <summary>
    /// This field is only present when the requested mode is DETAILED. It contains a list of edge structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edgeStructures")]
    public IReadOnlyList<NeptuneDbEdgeStructure>? EdgeStructures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PropertygraphSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumNodes.ValueEquals(other.NumNodes)
            && NumEdges.ValueEquals(other.NumEdges)
            && NumNodeLabels.ValueEquals(other.NumNodeLabels)
            && NumEdgeLabels.ValueEquals(other.NumEdgeLabels)
            && NodeLabels.ValueEquals(other.NodeLabels)
            && EdgeLabels.ValueEquals(other.EdgeLabels)
            && NumNodeProperties.ValueEquals(other.NumNodeProperties)
            && NumEdgeProperties.ValueEquals(other.NumEdgeProperties)
            && NodeProperties.ValueEquals(other.NodeProperties)
            && EdgeProperties.ValueEquals(other.EdgeProperties)
            && TotalNodePropertyValues.ValueEquals(other.TotalNodePropertyValues)
            && TotalEdgePropertyValues.ValueEquals(other.TotalEdgePropertyValues)
            && NodeStructures.ValueEquals(other.NodeStructures)
            && EdgeStructures.ValueEquals(other.EdgeStructures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumNodes);
        hash.AddValue(NumEdges);
        hash.AddValue(NumNodeLabels);
        hash.AddValue(NumEdgeLabels);
        hash.AddValue(NodeLabels);
        hash.AddValue(EdgeLabels);
        hash.AddValue(NumNodeProperties);
        hash.AddValue(NumEdgeProperties);
        hash.AddValue(NodeProperties);
        hash.AddValue(EdgeProperties);
        hash.AddValue(TotalNodePropertyValues);
        hash.AddValue(TotalEdgePropertyValues);
        hash.AddValue(NodeStructures);
        hash.AddValue(EdgeStructures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
