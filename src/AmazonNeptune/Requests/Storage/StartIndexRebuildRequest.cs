using AmazonNeptune.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Requests.Storage;

/// <summary>
/// The inputs of the StartIndexRebuild operation.
/// </summary>
public sealed record StartIndexRebuildRequest
{
    /// <summary>
    /// Specifies the scope of the rebuild operation. Possible values are: ALL - Rebuild all (quads and dictionaries). This is the default if not specified. QUADS - Rebuild only the quad indexes. DICTIONARIES - Rebuild only the dictionaries.
    /// </summary>
    public ScopeStartIndexRebuild? Scope { get; init; }

    /// <summary>
    /// The number of concurrent indexes to rebuild in parallel. If not specified, defaults to 1. Valid values are between 1 and the number of vCPUs available on the writer instance. If the value exceeds the available vCPUs, it is capped at the maximum instead of returning an InvalidParameterException. The effective (capped) value is returned in the response. Higher concurrency can shorten the overall rebuild, but also increases CPU and I/O load during the operation.
    /// </summary>
    public int? Concurrency { get; init; }

    /// <summary>
    /// Controls the buffer size used for tracking concurrent write operations during the index rebuild. If your database has high write traffic during the rebuild, a larger buffer prevents the operation from failing due to buffer overflow. Possible values are: LOW - Suitable for databases with light to moderate write activity. This is the default. MEDIUM - Recommended for databases with sustained write traffic or bulk loading. HIGH - Use when rebuilding indexes during heavy write workloads or continuous bulk data ingestion. If your rebuild fails and you are actively writing data to the database, retr
    /// </summary>
    public WriteBufferSizeStartIndexRebuild? WriteBufferSize { get; init; }

    public StorageIndexesRebuildsRequest? Body { get; init; }
}
