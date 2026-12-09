using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record GremlinQueryStatus
{
    /// <summary>
    /// The ID of the Gremlin query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The query string of the Gremlin query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    public string? QueryString { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryEvalStats")]
    public QueryEvalStats? QueryEvalStats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
