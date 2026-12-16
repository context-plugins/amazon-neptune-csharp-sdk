<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventSubscriptionApi — operations

Accessor: `client.EventSubscriptionApi` · Source: `src/AmazonNeptune/Api/EventSubscriptionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventSubscription(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateEventSubscriptionError>> CreateEventSubscriptionAsResult(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEventSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventSubscriptionRequest` | `src/AmazonNeptune/Requests/EventSubscriptionApi/CreateEventSubscriptionRequest.cs` |
| `ActionCreateEventSubscriptionRequest` | `src/AmazonNeptune/Models/ActionCreateEventSubscriptionRequest.cs` |
| `CreateEventSubscriptionError` | `src/AmazonNeptune/Errors/CreateEventSubscriptionError.cs` |

### DeleteEventSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventSubscription(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteEventSubscriptionError>> DeleteEventSubscriptionAsResult(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEventSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventSubscriptionRequest` | `src/AmazonNeptune/Requests/EventSubscriptionApi/DeleteEventSubscriptionRequest.cs` |
| `ActionDeleteEventSubscriptionRequest` | `src/AmazonNeptune/Models/ActionDeleteEventSubscriptionRequest.cs` |
| `DeleteEventSubscriptionError` | `src/AmazonNeptune/Errors/DeleteEventSubscriptionError.cs` |

### DescribeEventSubscriptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventSubscriptions(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventSubscriptionsError>> DescribeEventSubscriptionsAsResult(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventSubscriptionsRequest` | `src/AmazonNeptune/Requests/EventSubscriptionApi/DescribeEventSubscriptionsRequest.cs` |
| `ActionDescribeEventSubscriptionsRequest` | `src/AmazonNeptune/Models/ActionDescribeEventSubscriptionsRequest.cs` |
| `DescribeEventSubscriptionsError` | `src/AmazonNeptune/Errors/DescribeEventSubscriptionsError.cs` |

### ModifyEventSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyEventSubscription(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyEventSubscriptionError>> ModifyEventSubscriptionAsResult(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyEventSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyEventSubscriptionRequest` | `src/AmazonNeptune/Requests/EventSubscriptionApi/ModifyEventSubscriptionRequest.cs` |
| `ActionModifyEventSubscriptionRequest` | `src/AmazonNeptune/Models/ActionModifyEventSubscriptionRequest.cs` |
| `ModifyEventSubscriptionError` | `src/AmazonNeptune/Errors/ModifyEventSubscriptionError.cs` |

