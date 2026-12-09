namespace AmazonNeptune.Requests.Exporttasks;

/// <summary>
/// The inputs of the GetExportTask operation.
/// </summary>
public sealed record GetExportTaskRequest
{
    /// <summary>
    /// The unique identifier of the export task.
    /// </summary>
    public required string TaskIdentifier { get; init; }
}
