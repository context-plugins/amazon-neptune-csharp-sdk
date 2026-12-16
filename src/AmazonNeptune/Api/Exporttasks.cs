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
using AmazonNeptune.Requests.Exporttasks;

namespace AmazonNeptune.Api;

public sealed class Exporttasks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Exporttasks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelExportTaskOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelExportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancel the specified export task.
    /// </remarks>
    public Task<CancelExportTaskOutput> CancelExportTask(CancelExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/exporttasks/{taskIdentifier}"),
            [new TemplateParam("taskIdentifier", request.TaskIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CancelExportTaskOutput>(),
            CancelExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelExportTaskOutput"/> of <see cref="CancelExportTaskError"/> instance.</returns>
    /// <remarks>
    /// Cancel the specified export task.
    /// </remarks>
    public Task<ApiResult<CancelExportTaskOutput, CancelExportTaskError>> CancelExportTaskAsResult(CancelExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/exporttasks/{taskIdentifier}"),
            [new TemplateParam("taskIdentifier", request.TaskIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CancelExportTaskOutput>(),
            CancelExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetExportTaskOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetExportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a specified export task.
    /// </remarks>
    public Task<GetExportTaskOutput> GetExportTask(GetExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/exporttasks/{taskIdentifier}"),
            [new TemplateParam("taskIdentifier", request.TaskIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetExportTaskOutput>(),
            GetExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetExportTaskOutput"/> of <see cref="GetExportTaskError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a specified export task.
    /// </remarks>
    public Task<ApiResult<GetExportTaskOutput, GetExportTaskError>> GetExportTaskAsResult(GetExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/exporttasks/{taskIdentifier}"),
            [new TemplateParam("taskIdentifier", request.TaskIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetExportTaskOutput>(),
            GetExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Export Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListExportTasksOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListExportTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of export tasks.
    /// </remarks>
    public Task<ListExportTasksOutput> ListExportTasks(ListExportTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/exporttasks"),
            [],
            [
                new Param("graphIdentifier", request.GraphIdentifier),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListExportTasksOutput>(),
            ListExportTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Export Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListExportTasksOutput"/> of <see cref="ListExportTasksError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of export tasks.
    /// </remarks>
    public Task<ApiResult<ListExportTasksOutput, ListExportTasksError>> ListExportTasksAsResult(ListExportTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/exporttasks"),
            [],
            [
                new Param("graphIdentifier", request.GraphIdentifier),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListExportTasksOutput>(),
            ListExportTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartExportTaskOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartExportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Export data from an existing Neptune Analytics graph to Amazon S3. The graph state should be AVAILABLE.
    /// </remarks>
    public Task<StartExportTaskOutput> StartExportTask(StartExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/exporttasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartExportTaskOutput>(),
            StartExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartExportTaskOutput"/> of <see cref="StartExportTaskError"/> instance.</returns>
    /// <remarks>
    /// Export data from an existing Neptune Analytics graph to Amazon S3. The graph state should be AVAILABLE.
    /// </remarks>
    public Task<ApiResult<StartExportTaskOutput, StartExportTaskError>> StartExportTaskAsResult(StartExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Secondary("/exporttasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartExportTaskOutput>(),
            StartExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
