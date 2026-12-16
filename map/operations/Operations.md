<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonNeptune/Api/Operations.cs` · 33 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddSourceIdentifierToSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `AddSourceIdentifierToSubscription(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddSourceIdentifierToSubscriptionError>> AddSourceIdentifierToSubscriptionAsResult(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddSourceIdentifierToSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddSourceIdentifierToSubscriptionRequest` | `src/AmazonNeptune/Requests/Operations/AddSourceIdentifierToSubscriptionRequest.cs` |
| `ActionAddSourceIdentifierToSubscriptionRequest` | `src/AmazonNeptune/Models/ActionAddSourceIdentifierToSubscriptionRequest.cs` |
| `AddSourceIdentifierToSubscriptionError` | `src/AmazonNeptune/Errors/AddSourceIdentifierToSubscriptionError.cs` |

### CancelIndexRebuild

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelIndexRebuild(CancelIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RebuildId`
- **Returns**: `CancelIndexRebuildOutput`
- **Result**: `Task<ApiResult<CancelIndexRebuildOutput, CancelIndexRebuildError>> CancelIndexRebuildAsResult(CancelIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelIndexRebuildError>` — **Case A (typed)**
- **Error accessors**: `TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetCancelledByMaintenanceException([NotNullWhen(true)] out CancelledByMaintenanceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelIndexRebuildRequest` | `src/AmazonNeptune/Requests/Operations/CancelIndexRebuildRequest.cs` |
| `CancelIndexRebuildOutput` | `src/AmazonNeptune/Models/CancelIndexRebuildOutput.cs` |
| `CancelIndexRebuildError` | `src/AmazonNeptune/Errors/CancelIndexRebuildError.cs` |
| `ConstraintViolationException` | `src/AmazonNeptune/Models/ConstraintViolationException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `MethodNotAllowedException` | `src/AmazonNeptune/Models/MethodNotAllowedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `CancelledByMaintenanceException` | `src/AmazonNeptune/Models/CancelledByMaintenanceException.cs` |

### CopyDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CopyDbClusterParameterGroup(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyDbClusterParameterGroupError>> CopyDbClusterParameterGroupAsResult(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyDbClusterParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyDbClusterParameterGroupRequest` | `src/AmazonNeptune/Requests/Operations/CopyDbClusterParameterGroupRequest.cs` |
| `ActionCopyDbClusterParameterGroupRequest` | `src/AmazonNeptune/Models/ActionCopyDbClusterParameterGroupRequest.cs` |
| `CopyDbClusterParameterGroupError` | `src/AmazonNeptune/Errors/CopyDbClusterParameterGroupError.cs` |

### CopyDbClusterSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CopyDbClusterSnapshot(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyDbClusterSnapshotError>> CopyDbClusterSnapshotAsResult(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyDbClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyDbClusterSnapshotRequest` | `src/AmazonNeptune/Requests/Operations/CopyDbClusterSnapshotRequest.cs` |
| `ActionCopyDbClusterSnapshotRequest` | `src/AmazonNeptune/Models/ActionCopyDbClusterSnapshotRequest.cs` |
| `CopyDbClusterSnapshotError` | `src/AmazonNeptune/Errors/CopyDbClusterSnapshotError.cs` |

### CopyDbParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CopyDbParameterGroup(CopyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyDbParameterGroupError>> CopyDbParameterGroupAsResult(CopyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyDbParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyDbParameterGroupRequest` | `src/AmazonNeptune/Requests/Operations/CopyDbParameterGroupRequest.cs` |
| `ActionCopyDbParameterGroupRequest` | `src/AmazonNeptune/Models/ActionCopyDbParameterGroupRequest.cs` |
| `CopyDbParameterGroupError` | `src/AmazonNeptune/Errors/CopyDbParameterGroupError.cs` |

### DeleteDbSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbSubnetGroup(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbSubnetGroupError>> DeleteDbSubnetGroupAsResult(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbSubnetGroupRequest` | `src/AmazonNeptune/Requests/Operations/DeleteDbSubnetGroupRequest.cs` |
| `ActionDeleteDbSubnetGroupRequest` | `src/AmazonNeptune/Models/ActionDeleteDbSubnetGroupRequest.cs` |
| `DeleteDbSubnetGroupError` | `src/AmazonNeptune/Errors/DeleteDbSubnetGroupError.cs` |

### DeletePropertygraphStatistics

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePropertygraphStatistics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeletePropertygraphStatisticsOutput`
- **Result**: `Task<ApiResult<DeletePropertygraphStatisticsOutput, DeletePropertygraphStatisticsError>> DeletePropertygraphStatisticsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePropertygraphStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePropertygraphStatisticsOutput` | `src/AmazonNeptune/Models/DeletePropertygraphStatisticsOutput.cs` |
| `DeletePropertygraphStatisticsError` | `src/AmazonNeptune/Errors/DeletePropertygraphStatisticsError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |

### DescribeDbClusterParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterParameters(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterParametersError>> DescribeDbClusterParametersAsResult(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterParametersRequest` | `src/AmazonNeptune/Requests/Operations/DescribeDbClusterParametersRequest.cs` |
| `ActionDescribeDbClusterParametersRequest` | `src/AmazonNeptune/Models/ActionDescribeDbClusterParametersRequest.cs` |
| `DescribeDbClusterParametersError` | `src/AmazonNeptune/Errors/DescribeDbClusterParametersError.cs` |

### DescribeDbClusterSnapshotAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterSnapshotAttributes(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterSnapshotAttributesError>> DescribeDbClusterSnapshotAttributesAsResult(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterSnapshotAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterSnapshotAttributesRequest` | `src/AmazonNeptune/Requests/Operations/DescribeDbClusterSnapshotAttributesRequest.cs` |
| `ActionDescribeDbClusterSnapshotAttributesRequest` | `src/AmazonNeptune/Models/ActionDescribeDbClusterSnapshotAttributesRequest.cs` |
| `DescribeDbClusterSnapshotAttributesError` | `src/AmazonNeptune/Errors/DescribeDbClusterSnapshotAttributesError.cs` |

### DescribeDbParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbParameters(DescribeDbParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbParametersError>> DescribeDbParametersAsResult(DescribeDbParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbParametersRequest` | `src/AmazonNeptune/Requests/Operations/DescribeDbParametersRequest.cs` |
| `ActionDescribeDbParametersRequest` | `src/AmazonNeptune/Models/ActionDescribeDbParametersRequest.cs` |
| `DescribeDbParametersError` | `src/AmazonNeptune/Errors/DescribeDbParametersError.cs` |

### DescribeEngineDefaultClusterParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEngineDefaultClusterParameters(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEngineDefaultClusterParametersAsResult(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEngineDefaultClusterParametersRequest` | `src/AmazonNeptune/Requests/Operations/DescribeEngineDefaultClusterParametersRequest.cs` |
| `ActionDescribeEngineDefaultClusterParametersRequest` | `src/AmazonNeptune/Models/ActionDescribeEngineDefaultClusterParametersRequest.cs` |

### DescribeEngineDefaultParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEngineDefaultParameters(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEngineDefaultParametersAsResult(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEngineDefaultParametersRequest` | `src/AmazonNeptune/Requests/Operations/DescribeEngineDefaultParametersRequest.cs` |
| `ActionDescribeEngineDefaultParametersRequest` | `src/AmazonNeptune/Models/ActionDescribeEngineDefaultParametersRequest.cs` |

### DescribeEventCategories

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventCategories(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEventCategoriesAsResult(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEventCategoriesRequest` | `src/AmazonNeptune/Requests/Operations/DescribeEventCategoriesRequest.cs` |
| `ActionDescribeEventCategoriesRequest` | `src/AmazonNeptune/Models/ActionDescribeEventCategoriesRequest.cs` |

### DescribeOrderableDbInstanceOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrderableDbInstanceOptions(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeOrderableDbInstanceOptionsAsResult(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeOrderableDbInstanceOptionsRequest` | `src/AmazonNeptune/Requests/Operations/DescribeOrderableDbInstanceOptionsRequest.cs` |
| `ActionDescribeOrderableDbInstanceOptionsRequest` | `src/AmazonNeptune/Models/ActionDescribeOrderableDbInstanceOptionsRequest.cs` |

### DescribeValidDbInstanceModifications

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeValidDbInstanceModifications(DescribeValidDbInstanceModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeValidDbInstanceModificationsError>> DescribeValidDbInstanceModificationsAsResult(DescribeValidDbInstanceModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeValidDbInstanceModificationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeValidDbInstanceModificationsRequest` | `src/AmazonNeptune/Requests/Operations/DescribeValidDbInstanceModificationsRequest.cs` |
| `ActionDescribeValidDbInstanceModificationsRequest` | `src/AmazonNeptune/Models/ActionDescribeValidDbInstanceModificationsRequest.cs` |
| `DescribeValidDbInstanceModificationsError` | `src/AmazonNeptune/Errors/DescribeValidDbInstanceModificationsError.cs` |

### ExecuteFastReset

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteFastReset(ExecuteFastResetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ExecuteFastResetOutput`
- **Result**: `Task<ApiResult<ExecuteFastResetOutput, ExecuteFastResetError>> ExecuteFastResetAsResult(ExecuteFastResetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteFastResetError>` — **Case A (typed)**
- **Error accessors**: `TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value)` [405] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetServerShutdownException([NotNullWhen(true)] out ServerShutdownException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteFastResetRequest` | `src/AmazonNeptune/Requests/Operations/ExecuteFastResetRequest.cs` |
| `SystemRequest` | `src/AmazonNeptune/Models/SystemRequest.cs` |
| `ExecuteFastResetOutput` | `src/AmazonNeptune/Models/ExecuteFastResetOutput.cs` |
| `ExecuteFastResetError` | `src/AmazonNeptune/Errors/ExecuteFastResetError.cs` |
| `ConstraintViolationException` | `src/AmazonNeptune/Models/ConstraintViolationException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `MethodNotAllowedException` | `src/AmazonNeptune/Models/MethodNotAllowedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |
| `ServerShutdownException` | `src/AmazonNeptune/Models/ServerShutdownException.cs` |

### FailoverDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `FailoverDbCluster(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, FailoverDbClusterError>> FailoverDbClusterAsResult(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FailoverDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FailoverDbClusterRequest` | `src/AmazonNeptune/Requests/Operations/FailoverDbClusterRequest.cs` |
| `ActionFailoverDbClusterRequest` | `src/AmazonNeptune/Models/ActionFailoverDbClusterRequest.cs` |
| `FailoverDbClusterError` | `src/AmazonNeptune/Errors/FailoverDbClusterError.cs` |

### FailoverGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `FailoverGlobalCluster(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, FailoverGlobalClusterError>> FailoverGlobalClusterAsResult(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FailoverGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FailoverGlobalClusterRequest` | `src/AmazonNeptune/Requests/Operations/FailoverGlobalClusterRequest.cs` |
| `ActionFailoverGlobalClusterRequest` | `src/AmazonNeptune/Models/ActionFailoverGlobalClusterRequest.cs` |
| `FailoverGlobalClusterError` | `src/AmazonNeptune/Errors/FailoverGlobalClusterError.cs` |

### GetGraphSummary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4NeptuneGraph`
- **Signature**: `GetGraphSummary(GetGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GraphIdentifier`
- **Query params (wire ← C#)**: `mode` ← `Mode`
- **Returns**: `GetGraphSummaryOutput`
- **Result**: `Task<ApiResult<GetGraphSummaryOutput, GetGraphSummaryError>> GetGraphSummaryAsResult(GetGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGraphSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGraphSummaryRequest` | `src/AmazonNeptune/Requests/Operations/GetGraphSummaryRequest.cs` |
| `Mode` | `src/AmazonNeptune/Models/Enums/Mode.cs` |
| `GetGraphSummaryOutput` | `src/AmazonNeptune/Models/GetGraphSummaryOutput.cs` |
| `GetGraphSummaryError` | `src/AmazonNeptune/Errors/GetGraphSummaryError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `AccessDeniedException` | `src/AmazonNeptune/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### GetPropertygraphSummary

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPropertygraphSummary(GetPropertygraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `mode` ← `Mode`
- **Returns**: `GetPropertygraphSummaryOutput`
- **Result**: `Task<ApiResult<GetPropertygraphSummaryOutput, GetPropertygraphSummaryError>> GetPropertygraphSummaryAsResult(GetPropertygraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPropertygraphSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPropertygraphSummaryRequest` | `src/AmazonNeptune/Requests/Operations/GetPropertygraphSummaryRequest.cs` |
| `ModeVariantVcfqqe` | `src/AmazonNeptune/Models/Enums/ModeVariantVcfqqe.cs` |
| `GetPropertygraphSummaryOutput` | `src/AmazonNeptune/Models/GetPropertygraphSummaryOutput.cs` |
| `GetPropertygraphSummaryError` | `src/AmazonNeptune/Errors/GetPropertygraphSummaryError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |

### GetRdfGraphSummary

- **Server group**: `DefaultAmazonNeptuneOpenCypherApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRdfGraphSummary(GetRdfGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `mode` ← `Mode`
- **Returns**: `GetRdfGraphSummaryOutput`
- **Result**: `Task<ApiResult<GetRdfGraphSummaryOutput, GetRdfGraphSummaryError>> GetRdfGraphSummaryAsResult(GetRdfGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRdfGraphSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value)` [403] · `TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value)` [408] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRdfGraphSummaryRequest` | `src/AmazonNeptune/Requests/Operations/GetRdfGraphSummaryRequest.cs` |
| `ModeVariantVcfqqe` | `src/AmazonNeptune/Models/Enums/ModeVariantVcfqqe.cs` |
| `GetRdfGraphSummaryOutput` | `src/AmazonNeptune/Models/GetRdfGraphSummaryOutput.cs` |
| `GetRdfGraphSummaryError` | `src/AmazonNeptune/Errors/GetRdfGraphSummaryError.cs` |
| `BadRequestException` | `src/AmazonNeptune/Models/BadRequestException.cs` |
| `NeptuneDbAccessDeniedException` | `src/AmazonNeptune/Models/NeptuneDbAccessDeniedException.cs` |
| `ClientTimeoutException` | `src/AmazonNeptune/Models/ClientTimeoutException.cs` |
| `TooManyRequestsException` | `src/AmazonNeptune/Models/TooManyRequestsException.cs` |

### ModifyDbClusterSnapshotAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbClusterSnapshotAttribute(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbClusterSnapshotAttributeError>> ModifyDbClusterSnapshotAttributeAsResult(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbClusterSnapshotAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbClusterSnapshotAttributeRequest` | `src/AmazonNeptune/Requests/Operations/ModifyDbClusterSnapshotAttributeRequest.cs` |
| `ActionModifyDbClusterSnapshotAttributeRequest` | `src/AmazonNeptune/Models/ActionModifyDbClusterSnapshotAttributeRequest.cs` |
| `ModifyDbClusterSnapshotAttributeError` | `src/AmazonNeptune/Errors/ModifyDbClusterSnapshotAttributeError.cs` |

### ModifyDbSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbSubnetGroup(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbSubnetGroupError>> ModifyDbSubnetGroupAsResult(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbSubnetGroupRequest` | `src/AmazonNeptune/Requests/Operations/ModifyDbSubnetGroupRequest.cs` |
| `ActionModifyDbSubnetGroupRequest` | `src/AmazonNeptune/Models/ActionModifyDbSubnetGroupRequest.cs` |
| `ModifyDbSubnetGroupError` | `src/AmazonNeptune/Errors/ModifyDbSubnetGroupError.cs` |

### PromoteReadReplicaDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `PromoteReadReplicaDbCluster(PromoteReadReplicaDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PromoteReadReplicaDbClusterError>> PromoteReadReplicaDbClusterAsResult(PromoteReadReplicaDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PromoteReadReplicaDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PromoteReadReplicaDbClusterRequest` | `src/AmazonNeptune/Requests/Operations/PromoteReadReplicaDbClusterRequest.cs` |
| `ActionPromoteReadReplicaDbClusterRequest` | `src/AmazonNeptune/Models/ActionPromoteReadReplicaDbClusterRequest.cs` |
| `PromoteReadReplicaDbClusterError` | `src/AmazonNeptune/Errors/PromoteReadReplicaDbClusterError.cs` |

### RebootDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `RebootDbInstance(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RebootDbInstanceError>> RebootDbInstanceAsResult(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebootDbInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootDbInstanceRequest` | `src/AmazonNeptune/Requests/Operations/RebootDbInstanceRequest.cs` |
| `ActionRebootDbInstanceRequest` | `src/AmazonNeptune/Models/ActionRebootDbInstanceRequest.cs` |
| `RebootDbInstanceError` | `src/AmazonNeptune/Errors/RebootDbInstanceError.cs` |

### RemoveFromGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFromGlobalCluster(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveFromGlobalClusterError>> RemoveFromGlobalClusterAsResult(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFromGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFromGlobalClusterRequest` | `src/AmazonNeptune/Requests/Operations/RemoveFromGlobalClusterRequest.cs` |
| `ActionRemoveFromGlobalClusterRequest` | `src/AmazonNeptune/Models/ActionRemoveFromGlobalClusterRequest.cs` |
| `RemoveFromGlobalClusterError` | `src/AmazonNeptune/Errors/RemoveFromGlobalClusterError.cs` |

### RemoveSourceIdentifierFromSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveSourceIdentifierFromSubscription(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveSourceIdentifierFromSubscriptionError>> RemoveSourceIdentifierFromSubscriptionAsResult(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveSourceIdentifierFromSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveSourceIdentifierFromSubscriptionRequest` | `src/AmazonNeptune/Requests/Operations/RemoveSourceIdentifierFromSubscriptionRequest.cs` |
| `ActionRemoveSourceIdentifierFromSubscriptionRequest` | `src/AmazonNeptune/Models/ActionRemoveSourceIdentifierFromSubscriptionRequest.cs` |
| `RemoveSourceIdentifierFromSubscriptionError` | `src/AmazonNeptune/Errors/RemoveSourceIdentifierFromSubscriptionError.cs` |

### RemoveTagsFromResource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsFromResourceError>> RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromResourceRequest` | `src/AmazonNeptune/Requests/Operations/RemoveTagsFromResourceRequest.cs` |
| `ActionRemoveTagsFromResourceRequest` | `src/AmazonNeptune/Models/ActionRemoveTagsFromResourceRequest.cs` |
| `RemoveTagsFromResourceError` | `src/AmazonNeptune/Errors/RemoveTagsFromResourceError.cs` |

### StartGraph

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4NeptuneGraph`
- **Signature**: `StartGraph(StartGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GraphIdentifier`
- **Returns**: `StartGraphOutput`
- **Result**: `Task<ApiResult<StartGraphOutput, StartGraphError>> StartGraphAsResult(StartGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartGraphError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartGraphRequest` | `src/AmazonNeptune/Requests/Operations/StartGraphRequest.cs` |
| `StartGraphOutput` | `src/AmazonNeptune/Models/StartGraphOutput.cs` |
| `StartGraphError` | `src/AmazonNeptune/Errors/StartGraphError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonNeptune/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### StopGraph

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4NeptuneGraph`
- **Signature**: `StopGraph(StopGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GraphIdentifier`
- **Returns**: `StopGraphOutput`
- **Result**: `Task<ApiResult<StopGraphOutput, StopGraphError>> StopGraphAsResult(StopGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopGraphError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopGraphRequest` | `src/AmazonNeptune/Requests/Operations/StopGraphRequest.cs` |
| `StopGraphOutput` | `src/AmazonNeptune/Models/StopGraphOutput.cs` |
| `StopGraphError` | `src/AmazonNeptune/Errors/StopGraphError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonNeptune/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### SwitchoverGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `SwitchoverGlobalCluster(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SwitchoverGlobalClusterError>> SwitchoverGlobalClusterAsResult(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SwitchoverGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SwitchoverGlobalClusterRequest` | `src/AmazonNeptune/Requests/Operations/SwitchoverGlobalClusterRequest.cs` |
| `ActionSwitchoverGlobalClusterRequest` | `src/AmazonNeptune/Models/ActionSwitchoverGlobalClusterRequest.cs` |
| `SwitchoverGlobalClusterError` | `src/AmazonNeptune/Errors/SwitchoverGlobalClusterError.cs` |

### TagResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4NeptuneGraph`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonNeptune/Requests/Operations/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonNeptune/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonNeptune/Errors/TagResourceError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

### UntagResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4NeptuneGraph`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonNeptune/Requests/Operations/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonNeptune/Errors/UntagResourceError.cs` |
| `ValidationExceptionAmazonNeptuneExporttasksApi` | `src/AmazonNeptune/Models/ValidationExceptionAmazonNeptuneExporttasksApi.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

