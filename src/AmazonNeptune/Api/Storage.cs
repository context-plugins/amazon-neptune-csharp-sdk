using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonNeptune.Core;
using AmazonNeptune.Core.Exceptions;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Core.Request;
using AmazonNeptune.Core.Response;
using AmazonNeptune.Errors;
using AmazonNeptune.Models;
using AmazonNeptune.Requests.Storage;

namespace AmazonNeptune.Api;

public sealed class Storage
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Storage(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Index Rebuild Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIndexRebuildStatusOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIndexRebuildStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the status of an index rebuild operation. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetIndexRebuildStatus IAM action in that cluster.
    /// </remarks>
    public Task<GetIndexRebuildStatusOutput> GetIndexRebuildStatus(GetIndexRebuildStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/indexes/rebuilds/{rebuildId}"),
            [new TemplateParam("rebuildId", request.RebuildId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIndexRebuildStatusOutput>(),
            GetIndexRebuildStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Index Rebuild Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIndexRebuildStatusOutput"/> of <see cref="GetIndexRebuildStatusError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the status of an index rebuild operation. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetIndexRebuildStatus IAM action in that cluster.
    /// </remarks>
    public Task<ApiResult<GetIndexRebuildStatusOutput, GetIndexRebuildStatusError>> GetIndexRebuildStatusAsResult(GetIndexRebuildStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/indexes/rebuilds/{rebuildId}"),
            [new TemplateParam("rebuildId", request.RebuildId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIndexRebuildStatusOutput>(),
            GetIndexRebuildStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Storage Info
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStorageOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStorageInfoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves storage information for the Neptune database instance, including approximate total storage used and per-category size and entry counts. Storage categories include: Quad indexes - the indexes that store graph data, for both RDF (SPARQL) and Property Graph (Gremlin/openCypher) models. Dictionaries - the term dictionaries, including total dictionary storage and the portion used by blob (large value) entries. Undo logs - the undo logs, reported as a total size and the number of entries in the undo log list. Streams - the change-log streams. Schema - the schema. DFE statistics - the DFE engine statistics. System metadata - internal system metadata. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetStorageInfo IAM action in that cluster.
    /// </remarks>
    public Task<GetStorageOutput> GetStorageInfo(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/info"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStorageOutput>(),
            GetStorageInfoError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Storage Info
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetStorageOutput"/> of <see cref="GetStorageInfoError"/> instance.</returns>
    /// <remarks>
    /// Retrieves storage information for the Neptune database instance, including approximate total storage used and per-category size and entry counts. Storage categories include: Quad indexes - the indexes that store graph data, for both RDF (SPARQL) and Property Graph (Gremlin/openCypher) models. Dictionaries - the term dictionaries, including total dictionary storage and the portion used by blob (large value) entries. Undo logs - the undo logs, reported as a total size and the number of entries in the undo log list. Streams - the change-log streams. Schema - the schema. DFE statistics - the DFE engine statistics. System metadata - internal system metadata. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetStorageInfo IAM action in that cluster.
    /// </remarks>
    public Task<ApiResult<GetStorageOutput, GetStorageInfoError>> GetStorageInfoAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/info"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStorageOutput>(),
            GetStorageInfoError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Index Rebuilds
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIndexRebuildsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIndexRebuildsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of all index rebuild operation identifiers. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:ListIndexRebuilds IAM action in that cluster.
    /// </remarks>
    public Task<ListIndexRebuildsOutput> ListIndexRebuilds(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/indexes/rebuilds"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIndexRebuildsOutput>(),
            ListIndexRebuildsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Index Rebuilds
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIndexRebuildsOutput"/> of <see cref="ListIndexRebuildsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of all index rebuild operation identifiers. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:ListIndexRebuilds IAM action in that cluster.
    /// </remarks>
    public Task<ApiResult<ListIndexRebuildsOutput, ListIndexRebuildsError>> ListIndexRebuildsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/indexes/rebuilds"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIndexRebuildsOutput>(),
            ListIndexRebuildsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Index Rebuild
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartIndexRebuildOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartIndexRebuildError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiates an index rebuild operation to optimize storage and improve query performance. The rebuild operation reorganizes index to reclaim space and improve efficiency. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:StartIndexRebuild IAM action in that cluster.
    /// </remarks>
    public Task<StartIndexRebuildOutput> StartIndexRebuild(StartIndexRebuildRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/indexes/rebuilds"),
            [],
            [
                new Param("scope", request.Scope),
                new Param("concurrency", request.Concurrency),
                new Param("writeBufferSize", request.WriteBufferSize),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartIndexRebuildOutput>(),
            StartIndexRebuildError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Index Rebuild
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartIndexRebuildOutput"/> of <see cref="StartIndexRebuildError"/> instance.</returns>
    /// <remarks>
    /// Initiates an index rebuild operation to optimize storage and improve query performance. The rebuild operation reorganizes index to reclaim space and improve efficiency. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:StartIndexRebuild IAM action in that cluster.
    /// </remarks>
    public Task<ApiResult<StartIndexRebuildOutput, StartIndexRebuildError>> StartIndexRebuildAsResult(StartIndexRebuildRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonNeptuneOpenCypherApi("/storage/indexes/rebuilds"),
            [],
            [
                new Param("scope", request.Scope),
                new Param("concurrency", request.Concurrency),
                new Param("writeBufferSize", request.WriteBufferSize),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartIndexRebuildOutput>(),
            StartIndexRebuildError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
