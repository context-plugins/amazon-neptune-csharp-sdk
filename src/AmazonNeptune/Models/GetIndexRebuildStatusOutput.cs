using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record GetIndexRebuildStatusOutput
{
    /// <summary>
    /// The current status of the rebuild operation. See RebuildStatus for possible values: PREPARING, REBUILDING, COMPLETED, FAILED, CANCELLING or CANCELLED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonNeptuneStorageApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scope of the rebuild operation. See Scope for possible values: ALL, QUADS, or DICTIONARIES.
    /// </summary>
    [JsonPropertyName("scope")]
    public required Scope Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The concurrency in effect for this rebuild, as echoed from the original StartIndexRebuild request.
    /// </summary>
    [JsonPropertyName("concurrency")]
    public required int Concurrency { get; init; }

    /// <summary>
    /// The WriteBufferSize in effect for this rebuild, as echoed from the original StartIndexRebuild request.
    /// </summary>
    [JsonPropertyName("writeBufferSize")]
    public required WriteBufferSizeAmazonNeptuneStorageApi WriteBufferSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ISO-8601 timestamp indicating when the index rebuild operation started.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The percentage of the index rebuild operation that has been completed, expressed as an integer from 0 to 100.
    /// </summary>
    [JsonPropertyName("progressPercentage")]
    public required int ProgressPercentage { get; init; }

    /// <summary>
    /// The estimated ISO-8601 timestamp for when the index rebuild operation will complete. The estimate may change as the operation progresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedEndTime")]
    public string? EstimatedEndTime { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp indicating when the index rebuild operation completed. This field is only present when the operation has completed (status is COMPLETED, FAILED, or CANCELLED).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    /// <summary>
    /// The reason for the failure, if the rebuild operation failed. This field is only populated when the status is FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
