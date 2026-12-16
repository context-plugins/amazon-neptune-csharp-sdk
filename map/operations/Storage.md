<!-- Generated file — do not edit; regenerated with the SDK. -->

# Storage — operations

Accessor: `client.Storage` · Source: `src/AmazonNeptune/Api/Storage.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetIndexRebuildStatus

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIndexRebuildStatus(GetIndexRebuildStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RebuildId`
- **Returns**: `GetIndexRebuildStatusOutput`
- **Result**: `Task<ApiResult<GetIndexRebuildStatusOutput, GetIndexRebuildStatusError>> GetIndexRebuildStatusAsResult(GetIndexRebuildStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIndexRebuildStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIndexRebuildStatusRequest` | `src/AmazonNeptune/Requests/Storage/GetIndexRebuildStatusRequest.cs` |
| `GetIndexRebuildStatusOutput` | `src/AmazonNeptune/Models/GetIndexRebuildStatusOutput.cs` |
| `GetIndexRebuildStatusError` | `src/AmazonNeptune/Errors/GetIndexRebuildStatusError.cs` |
| `ConstraintViolationException` | `src/AmazonNeptune/Models/ConstraintViolationException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `MethodNotAllowedException` | `src/AmazonNeptune/Models/MethodNotAllowedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `InternalFailureException` | `src/AmazonNeptune/Models/InternalFailureException.cs` |

### GetStorageInfo

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStorageInfo(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetStorageOutput`
- **Result**: `Task<ApiResult<GetStorageOutput, GetStorageInfoError>> GetStorageInfoAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStorageInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStorageOutput` | `src/AmazonNeptune/Models/GetStorageOutput.cs` |
| `GetStorageInfoError` | `src/AmazonNeptune/Errors/GetStorageInfoError.cs` |
| `ConstraintViolationException` | `src/AmazonNeptune/Models/ConstraintViolationException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `MethodNotAllowedException` | `src/AmazonNeptune/Models/MethodNotAllowedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `InternalFailureException` | `src/AmazonNeptune/Models/InternalFailureException.cs` |

### ListIndexRebuilds

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIndexRebuilds(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListIndexRebuildsOutput`
- **Result**: `Task<ApiResult<ListIndexRebuildsOutput, ListIndexRebuildsError>> ListIndexRebuildsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIndexRebuildsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIndexRebuildsOutput` | `src/AmazonNeptune/Models/ListIndexRebuildsOutput.cs` |
| `ListIndexRebuildsError` | `src/AmazonNeptune/Errors/ListIndexRebuildsError.cs` |
| `ConstraintViolationException` | `src/AmazonNeptune/Models/ConstraintViolationException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `MethodNotAllowedException` | `src/AmazonNeptune/Models/MethodNotAllowedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `InternalFailureException` | `src/AmazonNeptune/Models/InternalFailureException.cs` |

### StartIndexRebuild

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartIndexRebuild(StartIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `scope` ← `Scope`, `concurrency` ← `Concurrency`, `writeBufferSize` ← `WriteBufferSize`
- **Returns**: `StartIndexRebuildOutput`
- **Result**: `Task<ApiResult<StartIndexRebuildOutput, StartIndexRebuildError>> StartIndexRebuildAsResult(StartIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartIndexRebuildError>` — **Case A (typed)**
- **Error accessors**: `TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetNeptuneDbResourceNotFoundException([NotNullWhen(true)] out NeptuneDbResourceNotFoundException? value)` [404] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartIndexRebuildRequest` | `src/AmazonNeptune/Requests/Storage/StartIndexRebuildRequest.cs` |
| `ScopeStartIndexRebuild` | `src/AmazonNeptune/Models/Enums/ScopeStartIndexRebuild.cs` |
| `WriteBufferSizeStartIndexRebuild` | `src/AmazonNeptune/Models/Enums/WriteBufferSizeStartIndexRebuild.cs` |
| `StorageIndexesRebuildsRequest` | `src/AmazonNeptune/Models/StorageIndexesRebuildsRequest.cs` |
| `StartIndexRebuildOutput` | `src/AmazonNeptune/Models/StartIndexRebuildOutput.cs` |
| `StartIndexRebuildError` | `src/AmazonNeptune/Errors/StartIndexRebuildError.cs` |
| `ConstraintViolationException` | `src/AmazonNeptune/Models/ConstraintViolationException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `NeptuneDbResourceNotFoundException` | `src/AmazonNeptune/Models/NeptuneDbResourceNotFoundException.cs` |
| `MethodNotAllowedException` | `src/AmazonNeptune/Models/MethodNotAllowedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `ConcurrentModificationException` | `src/AmazonNeptune/Models/ConcurrentModificationException.cs` |

