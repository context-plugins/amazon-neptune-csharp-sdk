namespace AmazonNeptune.Requests.Exporttasks;

/// <summary>
/// The inputs of the ListExportTasks operation.
/// </summary>
public sealed record ListExportTasksRequest
{
    /// <summary>
    /// The unique identifier of the Neptune Analytics graph.
    /// </summary>
    public string? GraphIdentifier { get; init; }

    /// <summary>
    /// Pagination token used to paginate input.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of export tasks to return.
    /// </summary>
    public int? MaxResults { get; init; }
}
