using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Extensions;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record RdfGraphSummary
{
    /// <summary>
    /// The number of distinct subjects in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numDistinctSubjects")]
    public int? NumDistinctSubjects { get; init; }

    /// <summary>
    /// The number of distinct predicates in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numDistinctPredicates")]
    public int? NumDistinctPredicates { get; init; }

    /// <summary>
    /// The number of quads in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numQuads")]
    public int? NumQuads { get; init; }

    /// <summary>
    /// The number of classes in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numClasses")]
    public int? NumClasses { get; init; }

    /// <summary>
    /// A list of the classes in the graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("classes")]
    public IReadOnlyList<string>? Classes { get; init; }

    /// <summary>
    /// "A list of predicates in the graph, along with the predicate counts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predicates")]
    public IReadOnlyList<int>? Predicates { get; init; }

    /// <summary>
    /// This field is only present when the request mode is DETAILED. It contains a list of subject structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subjectStructures")]
    public IReadOnlyList<SubjectStructure>? SubjectStructures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdfGraphSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumDistinctSubjects.ValueEquals(other.NumDistinctSubjects)
            && NumDistinctPredicates.ValueEquals(other.NumDistinctPredicates)
            && NumQuads.ValueEquals(other.NumQuads)
            && NumClasses.ValueEquals(other.NumClasses)
            && Classes.ValueEquals(other.Classes)
            && Predicates.ValueEquals(other.Predicates)
            && SubjectStructures.ValueEquals(other.SubjectStructures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumDistinctSubjects);
        hash.AddValue(NumDistinctPredicates);
        hash.AddValue(NumQuads);
        hash.AddValue(NumClasses);
        hash.AddValue(Classes);
        hash.AddValue(Predicates);
        hash.AddValue(SubjectStructures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
