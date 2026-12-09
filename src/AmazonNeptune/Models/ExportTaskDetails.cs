using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ExportTaskDetails
{
    /// <summary>
    /// The start time of the export task.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required string StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time elapsed, in seconds, since the start time of the export task.
    /// </summary>
    [JsonPropertyName("timeElapsedSeconds")]
    public required int TimeElapsedSeconds { get; init; }

    /// <summary>
    /// The number of progress percentage of the export task.
    /// </summary>
    [JsonPropertyName("progressPercentage")]
    public required int ProgressPercentage { get; init; }

    /// <summary>
    /// The number of exported vertices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numVerticesWritten")]
    public int? NumVerticesWritten { get; init; }

    /// <summary>
    /// The number of exported edges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numEdgesWritten")]
    public int? NumEdgesWritten { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
