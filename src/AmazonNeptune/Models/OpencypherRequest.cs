using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record OpencypherRequest
{
    /// <summary>
    /// The openCypher query string to be executed.
    /// </summary>
    [JsonPropertyName("openCypherQuery")]
    public required string OpenCypherQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The openCypher query parameters for query execution. See Examples of openCypher parameterized queries for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public string? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
