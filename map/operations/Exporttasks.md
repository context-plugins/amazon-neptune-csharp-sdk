<!-- Generated file — do not edit; regenerated with the SDK. -->

# Exporttasks — operations

Accessor: `client.Exporttasks` · Source: `src/AmazonNeptune/Api/Exporttasks.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelExportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelExportTask(CancelExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskIdentifier`
- **Returns**: `CancelExportTaskOutput`
- **Result**: `Task<ApiResult<CancelExportTaskOutput, CancelExportTaskError>> CancelExportTaskAsResult(CancelExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelExportTaskRequest` | `src/AmazonNeptune/Requests/Exporttasks/CancelExportTaskRequest.cs` |
| `CancelExportTaskOutput` | `src/AmazonNeptune/Models/CancelExportTaskOutput.cs` |
| `CancelExportTaskError` | `src/AmazonNeptune/Errors/CancelExportTaskError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonNeptune/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### GetExportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetExportTask(GetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskIdentifier`
- **Returns**: `GetExportTaskOutput`
- **Result**: `Task<ApiResult<GetExportTaskOutput, GetExportTaskError>> GetExportTaskAsResult(GetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetExportTaskRequest` | `src/AmazonNeptune/Requests/Exporttasks/GetExportTaskRequest.cs` |
| `GetExportTaskOutput` | `src/AmazonNeptune/Models/GetExportTaskOutput.cs` |
| `GetExportTaskError` | `src/AmazonNeptune/Errors/GetExportTaskError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### ListExportTasks

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListExportTasks(ListExportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `graphIdentifier` ← `GraphIdentifier`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListExportTasksOutput`
- **Result**: `Task<ApiResult<ListExportTasksOutput, ListExportTasksError>> ListExportTasksAsResult(ListExportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExportTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportTasksRequest` | `src/AmazonNeptune/Requests/Exporttasks/ListExportTasksRequest.cs` |
| `ListExportTasksOutput` | `src/AmazonNeptune/Models/ListExportTasksOutput.cs` |
| `ListExportTasksError` | `src/AmazonNeptune/Errors/ListExportTasksError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### StartExportTask

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartExportTask(StartExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartExportTaskOutput`
- **Result**: `Task<ApiResult<StartExportTaskOutput, StartExportTaskError>> StartExportTaskAsResult(StartExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartExportTaskRequest` | `src/AmazonNeptune/Requests/Exporttasks/StartExportTaskRequest.cs` |
| `ExporttasksRequest` | `src/AmazonNeptune/Models/ExporttasksRequest.cs` |
| `StartExportTaskOutput` | `src/AmazonNeptune/Models/StartExportTaskOutput.cs` |
| `StartExportTaskError` | `src/AmazonNeptune/Errors/StartExportTaskError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonNeptune/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

