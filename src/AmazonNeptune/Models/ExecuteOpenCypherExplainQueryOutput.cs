using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ExecuteOpenCypherExplainQueryOutput
{
    /// <summary>
    /// A text blob containing the openCypher explain results.
    /// </summary>
    [JsonPropertyName("results")]
    public required string Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
