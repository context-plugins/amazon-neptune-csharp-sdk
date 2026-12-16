<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbParameterGroupApi — operations

Accessor: `client.DbParameterGroupApi` · Source: `src/AmazonNeptune/Api/DbParameterGroupApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbParameterGroup(CreateDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbParameterGroupError>> CreateDbParameterGroupAsResult(CreateDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbParameterGroupRequest` | `src/AmazonNeptune/Requests/DbParameterGroupApi/CreateDbParameterGroupRequest.cs` |
| `ActionCreateDbParameterGroupRequest` | `src/AmazonNeptune/Models/ActionCreateDbParameterGroupRequest.cs` |
| `CreateDbParameterGroupError` | `src/AmazonNeptune/Errors/CreateDbParameterGroupError.cs` |

### DeleteDbParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbParameterGroup(DeleteDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbParameterGroupError>> DeleteDbParameterGroupAsResult(DeleteDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbParameterGroupRequest` | `src/AmazonNeptune/Requests/DbParameterGroupApi/DeleteDbParameterGroupRequest.cs` |
| `ActionDeleteDbParameterGroupRequest` | `src/AmazonNeptune/Models/ActionDeleteDbParameterGroupRequest.cs` |
| `DeleteDbParameterGroupError` | `src/AmazonNeptune/Errors/DeleteDbParameterGroupError.cs` |

### DescribeDbParameterGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbParameterGroups(DescribeDbParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbParameterGroupsError>> DescribeDbParameterGroupsAsResult(DescribeDbParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbParameterGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbParameterGroupsRequest` | `src/AmazonNeptune/Requests/DbParameterGroupApi/DescribeDbParameterGroupsRequest.cs` |
| `ActionDescribeDbParameterGroupsRequest` | `src/AmazonNeptune/Models/ActionDescribeDbParameterGroupsRequest.cs` |
| `DescribeDbParameterGroupsError` | `src/AmazonNeptune/Errors/DescribeDbParameterGroupsError.cs` |

### ModifyDbParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbParameterGroup(ModifyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbParameterGroupError>> ModifyDbParameterGroupAsResult(ModifyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbParameterGroupRequest` | `src/AmazonNeptune/Requests/DbParameterGroupApi/ModifyDbParameterGroupRequest.cs` |
| `ActionModifyDbParameterGroupRequest` | `src/AmazonNeptune/Models/ActionModifyDbParameterGroupRequest.cs` |
| `ModifyDbParameterGroupError` | `src/AmazonNeptune/Errors/ModifyDbParameterGroupError.cs` |

### ResetDbParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ResetDbParameterGroup(ResetDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ResetDbParameterGroupError>> ResetDbParameterGroupAsResult(ResetDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetDbParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetDbParameterGroupRequest` | `src/AmazonNeptune/Requests/DbParameterGroupApi/ResetDbParameterGroupRequest.cs` |
| `ActionResetDbParameterGroupRequest` | `src/AmazonNeptune/Models/ActionResetDbParameterGroupRequest.cs` |
| `ResetDbParameterGroupError` | `src/AmazonNeptune/Errors/ResetDbParameterGroupError.cs` |

