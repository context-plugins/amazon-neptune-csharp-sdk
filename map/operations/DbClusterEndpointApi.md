<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterEndpointApi — operations

Accessor: `client.DbClusterEndpointApi` · Source: `src/AmazonNeptune/Api/DbClusterEndpointApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbClusterEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbClusterEndpoint(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbClusterEndpointError>> CreateDbClusterEndpointAsResult(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbClusterEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbClusterEndpointRequest` | `src/AmazonNeptune/Requests/DbClusterEndpointApi/CreateDbClusterEndpointRequest.cs` |
| `ActionCreateDbClusterEndpointRequest` | `src/AmazonNeptune/Models/ActionCreateDbClusterEndpointRequest.cs` |
| `CreateDbClusterEndpointError` | `src/AmazonNeptune/Errors/CreateDbClusterEndpointError.cs` |

### DeleteDbClusterEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbClusterEndpoint(DeleteDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbClusterEndpointError>> DeleteDbClusterEndpointAsResult(DeleteDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbClusterEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbClusterEndpointRequest` | `src/AmazonNeptune/Requests/DbClusterEndpointApi/DeleteDbClusterEndpointRequest.cs` |
| `ActionDeleteDbClusterEndpointRequest` | `src/AmazonNeptune/Models/ActionDeleteDbClusterEndpointRequest.cs` |
| `DeleteDbClusterEndpointError` | `src/AmazonNeptune/Errors/DeleteDbClusterEndpointError.cs` |

### DescribeDbClusterEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterEndpoints(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterEndpointsError>> DescribeDbClusterEndpointsAsResult(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterEndpointsRequest` | `src/AmazonNeptune/Requests/DbClusterEndpointApi/DescribeDbClusterEndpointsRequest.cs` |
| `ActionDescribeDbClusterEndpointsRequest` | `src/AmazonNeptune/Models/ActionDescribeDbClusterEndpointsRequest.cs` |
| `DescribeDbClusterEndpointsError` | `src/AmazonNeptune/Errors/DescribeDbClusterEndpointsError.cs` |

### ModifyDbClusterEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbClusterEndpoint(ModifyDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbClusterEndpointError>> ModifyDbClusterEndpointAsResult(ModifyDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbClusterEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbClusterEndpointRequest` | `src/AmazonNeptune/Requests/DbClusterEndpointApi/ModifyDbClusterEndpointRequest.cs` |
| `ActionModifyDbClusterEndpointRequest` | `src/AmazonNeptune/Models/ActionModifyDbClusterEndpointRequest.cs` |
| `ModifyDbClusterEndpointError` | `src/AmazonNeptune/Errors/ModifyDbClusterEndpointError.cs` |

