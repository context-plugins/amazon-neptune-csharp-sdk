using AmazonNeptune.Models;

namespace AmazonNeptune.Requests.Exporttasks;

/// <summary>
/// The inputs of the StartExportTask operation.
/// </summary>
public sealed record StartExportTaskRequest
{
    public ExporttasksRequest? Body { get; init; }
}
