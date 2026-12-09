using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record OpencypherExplainRequest
{
    /// <summary>
    /// The openCypher query string.
    /// </summary>
    [JsonPropertyName("openCypherQuery")]
    public required string OpenCypherQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The openCypher query parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public string? Parameters { get; init; }

    /// <summary>
    /// The openCypher explain mode. Can be one of: static, dynamic, or details.
    /// </summary>
    [JsonPropertyName("explainMode")]
    public required ExplainMode ExplainMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
