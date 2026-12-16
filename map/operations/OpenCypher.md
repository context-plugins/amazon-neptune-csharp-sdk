<!-- Generated file — do not edit; regenerated with the SDK. -->

# OpenCypher — operations

Accessor: `client.OpenCypher` · Source: `src/AmazonNeptune/Api/OpenCypher.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelOpenCypherQuery

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelOpenCypherQuery(CancelOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QueryId`
- **Query params (wire ← C#)**: `silent` ← `Silent`
- **Returns**: `CancelOpenCypherQueryOutput`
- **Result**: `Task<ApiResult<CancelOpenCypherQueryOutput, CancelOpenCypherQueryError>> CancelOpenCypherQueryAsResult(CancelOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelOpenCypherQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelOpenCypherQueryRequest` | `src/AmazonNeptune/Requests/OpenCypher/CancelOpenCypherQueryRequest.cs` |
| `CancelOpenCypherQueryOutput` | `src/AmazonNeptune/Models/CancelOpenCypherQueryOutput.cs` |
| `CancelOpenCypherQueryError` | `src/AmazonNeptune/Errors/CancelOpenCypherQueryError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `ConcurrentModificationException` | `src/AmazonNeptune/Models/ConcurrentModificationException.cs` |

### ExecuteOpenCypherExplainQuery

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteOpenCypherExplainQuery(ExecuteOpenCypherExplainQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ExecuteOpenCypherExplainQueryOutput`
- **Result**: `Task<ApiResult<ExecuteOpenCypherExplainQueryOutput, ExecuteOpenCypherExplainQueryError>> ExecuteOpenCypherExplainQueryAsResult(ExecuteOpenCypherExplainQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteOpenCypherExplainQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetCancelledByMaintenanceException([NotNullWhen(true)] out CancelledByMaintenanceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteOpenCypherExplainQueryRequest` | `src/AmazonNeptune/Requests/OpenCypher/ExecuteOpenCypherExplainQueryRequest.cs` |
| `OpencypherExplainRequest` | `src/AmazonNeptune/Models/OpencypherExplainRequest.cs` |
| `ExecuteOpenCypherExplainQueryOutput` | `src/AmazonNeptune/Models/ExecuteOpenCypherExplainQueryOutput.cs` |
| `ExecuteOpenCypherExplainQueryError` | `src/AmazonNeptune/Errors/ExecuteOpenCypherExplainQueryError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `CancelledByMaintenanceException` | `src/AmazonNeptune/Models/CancelledByMaintenanceException.cs` |

### ExecuteOpenCypherQuery

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteOpenCypherQuery(ExecuteOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ExecuteOpenCypherQueryOutput`
- **Result**: `Task<ApiResult<ExecuteOpenCypherQueryOutput, ExecuteOpenCypherQueryError>> ExecuteOpenCypherQueryAsResult(ExecuteOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteOpenCypherQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetCancelledByMaintenanceException([NotNullWhen(true)] out CancelledByMaintenanceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteOpenCypherQueryRequest` | `src/AmazonNeptune/Requests/OpenCypher/ExecuteOpenCypherQueryRequest.cs` |
| `OpencypherRequest` | `src/AmazonNeptune/Models/OpencypherRequest.cs` |
| `ExecuteOpenCypherQueryOutput` | `src/AmazonNeptune/Models/ExecuteOpenCypherQueryOutput.cs` |
| `ExecuteOpenCypherQueryError` | `src/AmazonNeptune/Errors/ExecuteOpenCypherQueryError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `CancelledByMaintenanceException` | `src/AmazonNeptune/Models/CancelledByMaintenanceException.cs` |

### GetOpenCypherQueryStatus

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetOpenCypherQueryStatus(GetOpenCypherQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QueryId`
- **Returns**: `GetOpenCypherQueryStatusOutput`
- **Result**: `Task<ApiResult<GetOpenCypherQueryStatusOutput, GetOpenCypherQueryStatusError>> GetOpenCypherQueryStatusAsResult(GetOpenCypherQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOpenCypherQueryStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenCypherQueryStatusRequest` | `src/AmazonNeptune/Requests/OpenCypher/GetOpenCypherQueryStatusRequest.cs` |
| `GetOpenCypherQueryStatusOutput` | `src/AmazonNeptune/Models/GetOpenCypherQueryStatusOutput.cs` |
| `GetOpenCypherQueryStatusError` | `src/AmazonNeptune/Errors/GetOpenCypherQueryStatusError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `ConcurrentModificationException` | `src/AmazonNeptune/Models/ConcurrentModificationException.cs` |

### ListOpenCypherQueries

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListOpenCypherQueries(ListOpenCypherQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includeWaiting` ← `IncludeWaiting`
- **Returns**: `ListOpenCypherQueriesOutput`
- **Result**: `Task<ApiResult<ListOpenCypherQueriesOutput, ListOpenCypherQueriesError>> ListOpenCypherQueriesAsResult(ListOpenCypherQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOpenCypherQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOpenCypherQueriesRequest` | `src/AmazonNeptune/Requests/OpenCypher/ListOpenCypherQueriesRequest.cs` |
| `ListOpenCypherQueriesOutput` | `src/AmazonNeptune/Models/ListOpenCypherQueriesOutput.cs` |
| `ListOpenCypherQueriesError` | `src/AmazonNeptune/Errors/ListOpenCypherQueriesError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `ConcurrentModificationException` | `src/AmazonNeptune/Models/ConcurrentModificationException.cs` |

