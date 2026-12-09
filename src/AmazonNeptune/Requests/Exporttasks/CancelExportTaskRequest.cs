namespace AmazonNeptune.Requests.Exporttasks;

/// <summary>
/// The inputs of the CancelExportTask operation.
/// </summary>
public sealed record CancelExportTaskRequest
{
    /// <summary>
    /// The unique identifier of the export task.
    /// </summary>
    public required string TaskIdentifier { get; init; }
}
