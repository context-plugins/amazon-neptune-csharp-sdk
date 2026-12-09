using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record StartIndexRebuildOutput
{
    /// <summary>
    /// The current status of the rebuild operation. See RebuildStatus for possible values.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStartIndexRebuildOutput Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the index rebuild job. Use this ID with the GetIndexRebuildStatus operation to check the progress of the rebuild.
    /// </summary>
    [JsonPropertyName("rebuildId")]
    public required string RebuildId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scope of the rebuild operation that was requested. See Scope for possible values: ALL, QUADS, or DICTIONARIES.
    /// </summary>
    [JsonPropertyName("scope")]
    public required ScopeStartIndexRebuildOutput Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The effective concurrency used for this rebuild. This is the value supplied in the request, capped at the number of vCPUs on the writer instance.
    /// </summary>
    [JsonPropertyName("concurrency")]
    public required int Concurrency { get; init; }

    /// <summary>
    /// The WriteBufferSize applied to this rebuild. See the WriteBufferSize enum for possible values.
    /// </summary>
    [JsonPropertyName("writeBufferSize")]
    public required WriteBufferSizeStartIndexRebuildOutput WriteBufferSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
