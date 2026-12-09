using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record CancelExportTaskOutput
{
    /// <summary>
    /// The source graph identifier of the cancelled export task.
    /// </summary>
    [JsonPropertyName("graphId")]
    public required string GraphId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role that will allow the exporting of data to the destination.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the export task.
    /// </summary>
    [JsonPropertyName("taskId")]
    public required string TaskId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the export task. The status is CANCELLING when the export task is cancelled.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the cancelled export task.
    /// </summary>
    [JsonPropertyName("format")]
    public required Format Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 URI of the cancelled export task where data will be exported to.
    /// </summary>
    [JsonPropertyName("destination")]
    public required string Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The KMS key identifier of the cancelled export task.
    /// </summary>
    [JsonPropertyName("kmsKeyIdentifier")]
    public required string KmsKeyIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parquet type of the cancelled export task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parquetType")]
    public ParquetType? ParquetType { get; init; }

    /// <summary>
    /// The reason that the export task has this status value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
