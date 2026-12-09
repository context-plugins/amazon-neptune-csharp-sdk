namespace AmazonNeptune.Requests.OpenCypher;

/// <summary>
/// The inputs of the ListOpenCypherQueries operation.
/// </summary>
public sealed record ListOpenCypherQueriesRequest
{
    /// <summary>
    /// When set to TRUE and other parameters are not present, causes status information to be returned for waiting queries as well as for running queries.
    /// </summary>
    public bool? IncludeWaiting { get; init; }
}
