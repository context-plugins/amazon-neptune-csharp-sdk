using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record CancelIndexRebuildOutput
{
    /// <summary>
    /// The status of the cancellation request.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonNeptuneOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The concurrency of the rebuild being cancelled, echoed from the original StartIndexRebuild request.
    /// </summary>
    [JsonPropertyName("concurrency")]
    public required int Concurrency { get; init; }

    /// <summary>
    /// The WriteBufferSize of the rebuild being cancelled, echoed from the original StartIndexRebuild request.
    /// </summary>
    [JsonPropertyName("writeBufferSize")]
    public required WriteBufferSize WriteBufferSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
