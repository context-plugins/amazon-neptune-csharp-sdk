using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record UndoLogsMetrics
{
    /// <summary>
    /// The total size of the undo logs in bytes.
    /// </summary>
    [JsonPropertyName("sizeInBytes")]
    public required int SizeInBytes { get; init; }

    /// <summary>
    /// The number of entries in the undo log list.
    /// </summary>
    [JsonPropertyName("listSize")]
    public required int ListSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
