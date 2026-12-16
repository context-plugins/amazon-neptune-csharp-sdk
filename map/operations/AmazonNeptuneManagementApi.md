<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonNeptuneManagementApi — operations

Accessor: `client.AmazonNeptuneManagementApi` · Source: `src/AmazonNeptune/Api/AmazonNeptuneManagementApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTagsToResource

- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsToResourceError>> AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToResourceRequest` | `src/AmazonNeptune/Requests/AmazonNeptuneManagementApi/AddTagsToResourceRequest.cs` |
| `ActionAddTagsToResourceRequest` | `src/AmazonNeptune/Models/ActionAddTagsToResourceRequest.cs` |
| `AddTagsToResourceError` | `src/AmazonNeptune/Errors/AddTagsToResourceError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonNeptune/Requests/AmazonNeptuneManagementApi/ListTagsForResourceRequest.cs` |
| `ActionListTagsForResourceRequest` | `src/AmazonNeptune/Models/ActionListTagsForResourceRequest.cs` |
| `ListTagsForResourceError` | `src/AmazonNeptune/Errors/ListTagsForResourceError.cs` |

### ListTagsForResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4NeptuneGraph`
- **Signature**: `ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceOutput`
- **Result**: `Task<ApiResult<ListTagsForResourceOutput, ListTagsForResource2Error>> ListTagsForResource2AsResult(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource2Request` | `src/AmazonNeptune/Requests/AmazonNeptuneManagementApi/ListTagsForResource2Request.cs` |
| `ListTagsForResourceOutput` | `src/AmazonNeptune/Models/ListTagsForResourceOutput.cs` |
| `ListTagsForResource2Error` | `src/AmazonNeptune/Errors/ListTagsForResource2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonNeptune/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonNeptune/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonNeptune/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonNeptune/Models/InternalServerException.cs` |

