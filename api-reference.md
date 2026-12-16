# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonNeptuneClient](src/AmazonNeptune/AmazonNeptuneClient.cs)

## AmazonNeptuneManagementApi

> Source: [AmazonNeptuneManagementApi](src/AmazonNeptune/Api/AmazonNeptuneManagementApi.cs)

<details>
<summary><code>Task AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds metadata tags to an Amazon Neptune resource. These tags can also be used with cost allocation reporting to track cost associated with Amazon Neptune resources, or used in a Condition statement in an IAM policy for Amazon Neptune.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonNeptuneManagementApi.AddTagsToResource(new AddTagsToResourceRequest
    {
        Body = new ActionAddTagsToResourceRequest { ResourceName = "some example string", Tags = [new Tag()] },
    });
}
catch (ApiException<AddTagsToResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonNeptuneManagementApi.AddTagsToResourceAsResult(new AddTagsToResourceRequest
{
    Body = new ActionAddTagsToResourceRequest { ResourceName = "some example string", Tags = [new Tag()] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToResourceRequest](src/AmazonNeptune/Requests/AmazonNeptuneManagementApi/AddTagsToResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[AddTagsToResourceError](src/AmazonNeptune/Errors/AddTagsToResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsToResourceError&gt;&gt; AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags on an Amazon Neptune resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonNeptuneManagementApi.ListTagsForResource(new ListTagsForResourceRequest
    {
        Body = new ActionListTagsForResourceRequest { ResourceName = "some example string" },
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonNeptuneManagementApi.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    Body = new ActionListTagsForResourceRequest { ResourceName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonNeptune/Requests/AmazonNeptuneManagementApi/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonNeptune/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceOutput&gt; ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tags associated with a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonNeptuneManagementApi.ListTagsForResource2(new ListTagsForResource2Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
catch (ApiException<ListTagsForResource2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonNeptuneManagementApi.ListTagsForResource2AsResult(new ListTagsForResource2Request
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource2Request](src/AmazonNeptune/Requests/AmazonNeptuneManagementApi/ListTagsForResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceOutput](src/AmazonNeptune/Models/ListTagsForResourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource2Error](src/AmazonNeptune/Errors/ListTagsForResource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceOutput, ListTagsForResource2Error&gt;&gt; ListTagsForResource2AsResult(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterEndpointApi

> Source: [DbClusterEndpointApi](src/AmazonNeptune/Api/DbClusterEndpointApi.cs)

<details>
<summary><code>Task CreateDbClusterEndpoint(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new custom endpoint and associates it with an Amazon Neptune DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterEndpointApi.CreateDbClusterEndpoint(new CreateDbClusterEndpointRequest
    {
        Body = new ActionCreateDbClusterEndpointRequest
        {
            DbClusterIdentifier = "some example string",
            DbClusterEndpointIdentifier = "some example string",
            EndpointType = "some example string",
        },
    });
}
catch (ApiException<CreateDbClusterEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterEndpointApi.CreateDbClusterEndpointAsResult(new CreateDbClusterEndpointRequest
{
    Body = new ActionCreateDbClusterEndpointRequest
    {
        DbClusterIdentifier = "some example string",
        DbClusterEndpointIdentifier = "some example string",
        EndpointType = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterEndpointRequest](src/AmazonNeptune/Requests/DbClusterEndpointApi/CreateDbClusterEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CreateDbClusterEndpointError](src/AmazonNeptune/Errors/CreateDbClusterEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbClusterEndpointError&gt;&gt; CreateDbClusterEndpointAsResult(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbClusterEndpoint(DeleteDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom endpoint and removes it from an Amazon Neptune DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterEndpointApi.DeleteDbClusterEndpoint(new DeleteDbClusterEndpointRequest
    {
        Body = new ActionDeleteDbClusterEndpointRequest { DbClusterEndpointIdentifier = "some example string" },
    });
}
catch (ApiException<DeleteDbClusterEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterEndpointApi.DeleteDbClusterEndpointAsResult(new DeleteDbClusterEndpointRequest
{
    Body = new ActionDeleteDbClusterEndpointRequest { DbClusterEndpointIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterEndpointRequest](src/AmazonNeptune/Requests/DbClusterEndpointApi/DeleteDbClusterEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DeleteDbClusterEndpointError](src/AmazonNeptune/Errors/DeleteDbClusterEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbClusterEndpointError&gt;&gt; DeleteDbClusterEndpointAsResult(DeleteDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterEndpoints(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about endpoints for an Amazon Neptune DB cluster. This operation can also return information for Amazon RDS clusters and Amazon DocDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterEndpointApi.DescribeDbClusterEndpoints(new DescribeDbClusterEndpointsRequest
    {
        Body = new ActionDescribeDbClusterEndpointsRequest(),
    });
}
catch (ApiException<DescribeDbClusterEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterEndpointApi.DescribeDbClusterEndpointsAsResult(new DescribeDbClusterEndpointsRequest
{
    Body = new ActionDescribeDbClusterEndpointsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterEndpointsRequest](src/AmazonNeptune/Requests/DbClusterEndpointApi/DescribeDbClusterEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterEndpointsError](src/AmazonNeptune/Errors/DescribeDbClusterEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterEndpointsError&gt;&gt; DescribeDbClusterEndpointsAsResult(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbClusterEndpoint(ModifyDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the properties of an endpoint in an Amazon Neptune DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterEndpointApi.ModifyDbClusterEndpoint(new ModifyDbClusterEndpointRequest
    {
        Body = new ActionModifyDbClusterEndpointRequest { DbClusterEndpointIdentifier = "some example string" },
    });
}
catch (ApiException<ModifyDbClusterEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterEndpointApi.ModifyDbClusterEndpointAsResult(new ModifyDbClusterEndpointRequest
{
    Body = new ActionModifyDbClusterEndpointRequest { DbClusterEndpointIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterEndpointRequest](src/AmazonNeptune/Requests/DbClusterEndpointApi/ModifyDbClusterEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ModifyDbClusterEndpointError](src/AmazonNeptune/Errors/ModifyDbClusterEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbClusterEndpointError&gt;&gt; ModifyDbClusterEndpointAsResult(ModifyDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterParameterGroupApi

> Source: [DbClusterParameterGroupApi](src/AmazonNeptune/Api/DbClusterParameterGroupApi.cs)

<details>
<summary><code>Task CreateDbClusterParameterGroup(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DB cluster parameter group. Parameters in a DB cluster parameter group apply to all of the instances in a DB cluster. A DB cluster parameter group is initially created with the default parameters for the database engine used by instances in the DB cluster. To provide custom values for any of the parameters, you must modify the group after creating it using ModifyDBClusterParameterGroup. Once you've created a DB cluster parameter group, you need to associate it with your DB cluster using ModifyDBCluster. When you associate a new DB cluster parameter group with a running DB cluster, you need to reboot the DB instances in the DB cluster without failover for the new DB cluster parameter group and associated settings to take effect. After you create a DB cluster parameter group, you should wait at least 5 minutes before creating your first DB cluster that uses that DB cluster parameter group as the default parameter group. This allows Amazon Neptune to fully complete the create action before the DB cluster parameter group is used as the default for a new DB cluster. This is especially important for parameters that are critical when creating the default database for a DB cl

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.CreateDbClusterParameterGroup(new CreateDbClusterParameterGroupRequest
    {
        Body = new ActionCreateDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            DbParameterGroupFamily = "some example string",
            Description = "some example string",
        },
    });
}
catch (ApiException<CreateDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.CreateDbClusterParameterGroupAsResult(
    new CreateDbClusterParameterGroupRequest
    {
        Body = new ActionCreateDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            DbParameterGroupFamily = "some example string",
            Description = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterParameterGroupRequest](src/AmazonNeptune/Requests/DbClusterParameterGroupApi/CreateDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CreateDbClusterParameterGroupError](src/AmazonNeptune/Errors/CreateDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbClusterParameterGroupError&gt;&gt; CreateDbClusterParameterGroupAsResult(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbClusterParameterGroup(DeleteDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified DB cluster parameter group. The DB cluster parameter group to be deleted can't be associated with any DB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.DeleteDbClusterParameterGroup(new DeleteDbClusterParameterGroupRequest
    {
        Body = new ActionDeleteDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
}
catch (ApiException<DeleteDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.DeleteDbClusterParameterGroupAsResult(
    new DeleteDbClusterParameterGroupRequest
    {
        Body = new ActionDeleteDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterParameterGroupRequest](src/AmazonNeptune/Requests/DbClusterParameterGroupApi/DeleteDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DeleteDbClusterParameterGroupError](src/AmazonNeptune/Errors/DeleteDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbClusterParameterGroupError&gt;&gt; DeleteDbClusterParameterGroupAsResult(DeleteDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterParameterGroups(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DBClusterParameterGroup descriptions. If a DBClusterParameterGroupName parameter is specified, the list will contain only the description of the specified DB cluster parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.DescribeDbClusterParameterGroups(new DescribeDbClusterParameterGroupsRequest
    {
        Body = new ActionDescribeDbClusterParameterGroupsRequest(),
    });
}
catch (ApiException<DescribeDbClusterParameterGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.DescribeDbClusterParameterGroupsAsResult(
    new DescribeDbClusterParameterGroupsRequest { Body = new ActionDescribeDbClusterParameterGroupsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterParameterGroupsRequest](src/AmazonNeptune/Requests/DbClusterParameterGroupApi/DescribeDbClusterParameterGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterParameterGroupsError](src/AmazonNeptune/Errors/DescribeDbClusterParameterGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterParameterGroupsError&gt;&gt; DescribeDbClusterParameterGroupsAsResult(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbClusterParameterGroup(ModifyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a DB cluster parameter group. To modify more than one parameter, submit a list of the following: ParameterName, ParameterValue, and ApplyMethod. A maximum of 20 parameters can be modified in a single request. Changes to dynamic parameters are applied immediately. Changes to static parameters require a reboot without failover to the DB cluster associated with the parameter group before the change can take effect. After you create a DB cluster parameter group, you should wait at least 5 minutes before creating your first DB cluster that uses that DB cluster parameter group as the default parameter group. This allows Amazon Neptune to fully complete the create action before the parameter group is used as the default for a new DB cluster. This is especially important for parameters that are critical when creating the default database for a DB cluster, such as the character set for the default database defined by the character_set_database parameter. You can use the Parameter Groups option of the Amazon Neptune console or the DescribeDBClusterParameters command to verify that your DB cluster parameter group has been created or modified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.ModifyDbClusterParameterGroup(new ModifyDbClusterParameterGroupRequest
    {
        Body = new ActionModifyDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            Parameters = [new Parameter()],
        },
    });
}
catch (ApiException<ModifyDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.ModifyDbClusterParameterGroupAsResult(
    new ModifyDbClusterParameterGroupRequest
    {
        Body = new ActionModifyDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            Parameters = [new Parameter()],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterParameterGroupRequest](src/AmazonNeptune/Requests/DbClusterParameterGroupApi/ModifyDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ModifyDbClusterParameterGroupError](src/AmazonNeptune/Errors/ModifyDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbClusterParameterGroupError&gt;&gt; ModifyDbClusterParameterGroupAsResult(ModifyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResetDbClusterParameterGroup(ResetDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a DB cluster parameter group to the default value. To reset specific parameters submit a list of the following: ParameterName and ApplyMethod. To reset the entire DB cluster parameter group, specify the DBClusterParameterGroupName and ResetAllParameters parameters. When resetting the entire group, dynamic parameters are updated immediately and static parameters are set to pending-reboot to take effect on the next DB instance restart or RebootDBInstance request. You must call RebootDBInstance for every DB instance in your DB cluster that you want the updated static parameter to apply to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.ResetDbClusterParameterGroup(new ResetDbClusterParameterGroupRequest
    {
        Body = new ActionResetDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
}
catch (ApiException<ResetDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.ResetDbClusterParameterGroupAsResult(
    new ResetDbClusterParameterGroupRequest
    {
        Body = new ActionResetDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetDbClusterParameterGroupRequest](src/AmazonNeptune/Requests/DbClusterParameterGroupApi/ResetDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ResetDbClusterParameterGroupError](src/AmazonNeptune/Errors/ResetDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResetDbClusterParameterGroupError&gt;&gt; ResetDbClusterParameterGroupAsResult(ResetDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbParameterGroupApi

> Source: [DbParameterGroupApi](src/AmazonNeptune/Api/DbParameterGroupApi.cs)

<details>
<summary><code>Task CreateDbParameterGroup(CreateDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DB parameter group. A DB parameter group is initially created with the default parameters for the database engine used by the DB instance. To provide custom values for any of the parameters, you must modify the group after creating it using ModifyDBParameterGroup. Once you've created a DB parameter group, you need to associate it with your DB instance using ModifyDBInstance. When you associate a new DB parameter group with a running DB instance, you need to reboot the DB instance without failover for the new DB parameter group and associated settings to take effect. After you create a DB parameter group, you should wait at least 5 minutes before creating your first DB instance that uses that DB parameter group as the default parameter group. This allows Amazon Neptune to fully complete the create action before the parameter group is used as the default for a new DB instance. This is especially important for parameters that are critical when creating the default database for a DB instance, such as the character set for the default database defined by the character_set_database parameter. You can use the Parameter Groups option of the Amazon Neptune console or the Descr

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbParameterGroupApi.CreateDbParameterGroup(new CreateDbParameterGroupRequest
    {
        Body = new ActionCreateDbParameterGroupRequest
        {
            DbParameterGroupName = "some example string",
            DbParameterGroupFamily = "some example string",
            Description = "some example string",
        },
    });
}
catch (ApiException<CreateDbParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbParameterGroupApi.CreateDbParameterGroupAsResult(new CreateDbParameterGroupRequest
{
    Body = new ActionCreateDbParameterGroupRequest
    {
        DbParameterGroupName = "some example string",
        DbParameterGroupFamily = "some example string",
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbParameterGroupRequest](src/AmazonNeptune/Requests/DbParameterGroupApi/CreateDbParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CreateDbParameterGroupError](src/AmazonNeptune/Errors/CreateDbParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbParameterGroupError&gt;&gt; CreateDbParameterGroupAsResult(CreateDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbParameterGroup(DeleteDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified DBParameterGroup. The DBParameterGroup to be deleted can't be associated with any DB instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbParameterGroupApi.DeleteDbParameterGroup(new DeleteDbParameterGroupRequest
    {
        Body = new ActionDeleteDbParameterGroupRequest { DbParameterGroupName = "some example string" },
    });
}
catch (ApiException<DeleteDbParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbParameterGroupApi.DeleteDbParameterGroupAsResult(new DeleteDbParameterGroupRequest
{
    Body = new ActionDeleteDbParameterGroupRequest { DbParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbParameterGroupRequest](src/AmazonNeptune/Requests/DbParameterGroupApi/DeleteDbParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DeleteDbParameterGroupError](src/AmazonNeptune/Errors/DeleteDbParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbParameterGroupError&gt;&gt; DeleteDbParameterGroupAsResult(DeleteDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbParameterGroups(DescribeDbParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DBParameterGroup descriptions. If a DBParameterGroupName is specified, the list will contain only the description of the specified DB parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbParameterGroupApi.DescribeDbParameterGroups(new DescribeDbParameterGroupsRequest
    {
        Body = new ActionDescribeDbParameterGroupsRequest(),
    });
}
catch (ApiException<DescribeDbParameterGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbParameterGroupApi.DescribeDbParameterGroupsAsResult(new DescribeDbParameterGroupsRequest
{
    Body = new ActionDescribeDbParameterGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbParameterGroupsRequest](src/AmazonNeptune/Requests/DbParameterGroupApi/DescribeDbParameterGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeDbParameterGroupsError](src/AmazonNeptune/Errors/DescribeDbParameterGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbParameterGroupsError&gt;&gt; DescribeDbParameterGroupsAsResult(DescribeDbParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbParameterGroup(ModifyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a DB parameter group. To modify more than one parameter, submit a list of the following: ParameterName, ParameterValue, and ApplyMethod. A maximum of 20 parameters can be modified in a single request. Changes to dynamic parameters are applied immediately. Changes to static parameters require a reboot without failover to the DB instance associated with the parameter group before the change can take effect. After you modify a DB parameter group, you should wait at least 5 minutes before creating your first DB instance that uses that DB parameter group as the default parameter group. This allows Amazon Neptune to fully complete the modify action before the parameter group is used as the default for a new DB instance. This is especially important for parameters that are critical when creating the default database for a DB instance, such as the character set for the default database defined by the character_set_database parameter. You can use the Parameter Groups option of the Amazon Neptune console or the DescribeDBParameters command to verify that your DB parameter group has been created or modified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbParameterGroupApi.ModifyDbParameterGroup(new ModifyDbParameterGroupRequest
    {
        Body = new ActionModifyDbParameterGroupRequest
        {
            DbParameterGroupName = "some example string",
            Parameters = [new Parameter()],
        },
    });
}
catch (ApiException<ModifyDbParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbParameterGroupApi.ModifyDbParameterGroupAsResult(new ModifyDbParameterGroupRequest
{
    Body = new ActionModifyDbParameterGroupRequest
    {
        DbParameterGroupName = "some example string",
        Parameters = [new Parameter()],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbParameterGroupRequest](src/AmazonNeptune/Requests/DbParameterGroupApi/ModifyDbParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ModifyDbParameterGroupError](src/AmazonNeptune/Errors/ModifyDbParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbParameterGroupError&gt;&gt; ModifyDbParameterGroupAsResult(ModifyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResetDbParameterGroup(ResetDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a DB parameter group to the engine/system default value. To reset specific parameters, provide a list of the following: ParameterName and ApplyMethod. To reset the entire DB parameter group, specify the DBParameterGroup name and ResetAllParameters parameters. When resetting the entire group, dynamic parameters are updated immediately and static parameters are set to pending-reboot to take effect on the next DB instance restart or RebootDBInstance request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbParameterGroupApi.ResetDbParameterGroup(new ResetDbParameterGroupRequest
    {
        Body = new ActionResetDbParameterGroupRequest { DbParameterGroupName = "some example string" },
    });
}
catch (ApiException<ResetDbParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbParameterGroupApi.ResetDbParameterGroupAsResult(new ResetDbParameterGroupRequest
{
    Body = new ActionResetDbParameterGroupRequest { DbParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetDbParameterGroupRequest](src/AmazonNeptune/Requests/DbParameterGroupApi/ResetDbParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ResetDbParameterGroupError](src/AmazonNeptune/Errors/ResetDbParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResetDbParameterGroupError&gt;&gt; ResetDbParameterGroupAsResult(ResetDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventSubscriptionApi

> Source: [EventSubscriptionApi](src/AmazonNeptune/Api/EventSubscriptionApi.cs)

<details>
<summary><code>Task CreateEventSubscription(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an event notification subscription. This action requires a topic ARN (Amazon Resource Name) created by either the Neptune console, the SNS console, or the SNS API. To obtain an ARN with SNS, you must create a topic in Amazon SNS and subscribe to the topic. The ARN is displayed in the SNS console. You can specify the type of source (SourceType) you want to be notified of, provide a list of Neptune sources (SourceIds) that triggers the events, and provide a list of event categories (EventCategories) for events you want to be notified of. For example, you can specify SourceType = db-instance, SourceIds = mydbinstance1, mydbinstance2 and EventCategories = Availability, Backup. If you specify both the SourceType and SourceIds, such as SourceType = db-instance and SourceIdentifier = myDBInstance1, you are notified of all the db-instance events for the specified source. If you specify a SourceType but do not specify a SourceIdentifier, you receive notice of the events for that source type for all your Neptune sources. If you do not specify either the SourceType nor the SourceIdentifier, you are notified of events generated from all Neptune sources belonging to your customer accoun

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.CreateEventSubscription(new CreateEventSubscriptionRequest
    {
        Body = new ActionCreateEventSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SnsTopicArn = "some example string",
        },
    });
}
catch (ApiException<CreateEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.CreateEventSubscriptionAsResult(new CreateEventSubscriptionRequest
{
    Body = new ActionCreateEventSubscriptionRequest
    {
        SubscriptionName = "some example string",
        SnsTopicArn = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventSubscriptionRequest](src/AmazonNeptune/Requests/EventSubscriptionApi/CreateEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CreateEventSubscriptionError](src/AmazonNeptune/Errors/CreateEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateEventSubscriptionError&gt;&gt; CreateEventSubscriptionAsResult(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventSubscription(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.DeleteEventSubscription(new DeleteEventSubscriptionRequest
    {
        Body = new ActionDeleteEventSubscriptionRequest { SubscriptionName = "some example string" },
    });
}
catch (ApiException<DeleteEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.DeleteEventSubscriptionAsResult(new DeleteEventSubscriptionRequest
{
    Body = new ActionDeleteEventSubscriptionRequest { SubscriptionName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventSubscriptionRequest](src/AmazonNeptune/Requests/EventSubscriptionApi/DeleteEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DeleteEventSubscriptionError](src/AmazonNeptune/Errors/DeleteEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteEventSubscriptionError&gt;&gt; DeleteEventSubscriptionAsResult(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventSubscriptions(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the subscription descriptions for a customer account. The description for a subscription includes SubscriptionName, SNSTopicARN, CustomerID, SourceType, SourceID, CreationTime, and Status. If you specify a SubscriptionName, lists the description for that subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.DescribeEventSubscriptions(new DescribeEventSubscriptionsRequest
    {
        Body = new ActionDescribeEventSubscriptionsRequest(),
    });
}
catch (ApiException<DescribeEventSubscriptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.DescribeEventSubscriptionsAsResult(new DescribeEventSubscriptionsRequest
{
    Body = new ActionDescribeEventSubscriptionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventSubscriptionsRequest](src/AmazonNeptune/Requests/EventSubscriptionApi/DescribeEventSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeEventSubscriptionsError](src/AmazonNeptune/Errors/DescribeEventSubscriptionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventSubscriptionsError&gt;&gt; DescribeEventSubscriptionsAsResult(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyEventSubscription(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing event notification subscription. Note that you can't modify the source identifiers using this call; to change source identifiers for a subscription, use the AddSourceIdentifierToSubscription and RemoveSourceIdentifierFromSubscription calls. You can see a list of the event categories for a given SourceType by using the DescribeEventCategories action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.ModifyEventSubscription(new ModifyEventSubscriptionRequest
    {
        Body = new ActionModifyEventSubscriptionRequest { SubscriptionName = "some example string" },
    });
}
catch (ApiException<ModifyEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.ModifyEventSubscriptionAsResult(new ModifyEventSubscriptionRequest
{
    Body = new ActionModifyEventSubscriptionRequest { SubscriptionName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyEventSubscriptionRequest](src/AmazonNeptune/Requests/EventSubscriptionApi/ModifyEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ModifyEventSubscriptionError](src/AmazonNeptune/Errors/ModifyEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyEventSubscriptionError&gt;&gt; ModifyEventSubscriptionAsResult(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Exporttasks

> Source: [Exporttasks](src/AmazonNeptune/Api/Exporttasks.cs)

<details>
<summary><code>Task&lt;CancelExportTaskOutput&gt; CancelExportTask(CancelExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancel the specified export task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exporttasks.CancelExportTask(new CancelExportTaskRequest
    {
        TaskIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CancelExportTaskOutput
}
catch (ApiException<CancelExportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exporttasks.CancelExportTaskAsResult(new CancelExportTaskRequest
{
    TaskIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelExportTaskOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelExportTaskRequest](src/AmazonNeptune/Requests/Exporttasks/CancelExportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelExportTaskOutput](src/AmazonNeptune/Models/CancelExportTaskOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CancelExportTaskError](src/AmazonNeptune/Errors/CancelExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelExportTaskOutput, CancelExportTaskError&gt;&gt; CancelExportTaskAsResult(CancelExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetExportTaskOutput&gt; GetExportTask(GetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a specified export task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exporttasks.GetExportTask(new GetExportTaskRequest
    {
        TaskIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetExportTaskOutput
}
catch (ApiException<GetExportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exporttasks.GetExportTaskAsResult(new GetExportTaskRequest
{
    TaskIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetExportTaskOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetExportTaskRequest](src/AmazonNeptune/Requests/Exporttasks/GetExportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetExportTaskOutput](src/AmazonNeptune/Models/GetExportTaskOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetExportTaskError](src/AmazonNeptune/Errors/GetExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetExportTaskOutput, GetExportTaskError&gt;&gt; GetExportTaskAsResult(GetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListExportTasksOutput&gt; ListExportTasks(ListExportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of export tasks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exporttasks.ListExportTasks(new ListExportTasksRequest());
    // TODO: Handle 'response' of type ListExportTasksOutput
}
catch (ApiException<ListExportTasksError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exporttasks.ListExportTasksAsResult(new ListExportTasksRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListExportTasksOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExportTasksRequest](src/AmazonNeptune/Requests/Exporttasks/ListExportTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListExportTasksOutput](src/AmazonNeptune/Models/ListExportTasksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ListExportTasksError](src/AmazonNeptune/Errors/ListExportTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListExportTasksOutput, ListExportTasksError&gt;&gt; ListExportTasksAsResult(ListExportTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartExportTaskOutput&gt; StartExportTask(StartExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export data from an existing Neptune Analytics graph to Amazon S3. The graph state should be AVAILABLE.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exporttasks.StartExportTask(new StartExportTaskRequest());
    // TODO: Handle 'response' of type StartExportTaskOutput
}
catch (ApiException<StartExportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Exporttasks.StartExportTaskAsResult(new StartExportTaskRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartExportTaskOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartExportTaskRequest](src/AmazonNeptune/Requests/Exporttasks/StartExportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartExportTaskOutput](src/AmazonNeptune/Models/StartExportTaskOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[StartExportTaskError](src/AmazonNeptune/Errors/StartExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartExportTaskOutput, StartExportTaskError&gt;&gt; StartExportTaskAsResult(StartExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OpenCypher

> Source: [OpenCypher](src/AmazonNeptune/Api/OpenCypher.cs)

<details>
<summary><code>Task&lt;CancelOpenCypherQueryOutput&gt; CancelOpenCypherQuery(CancelOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a specified openCypher query. See Neptune openCypher status endpoint for more information. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:CancelQuery IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenCypher.CancelOpenCypherQuery(new CancelOpenCypherQueryRequest
    {
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type CancelOpenCypherQueryOutput
}
catch (ApiException<CancelOpenCypherQueryError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenCypher.CancelOpenCypherQueryAsResult(new CancelOpenCypherQueryRequest
{
    QueryId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelOpenCypherQueryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelOpenCypherQueryRequest](src/AmazonNeptune/Requests/OpenCypher/CancelOpenCypherQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelOpenCypherQueryOutput](src/AmazonNeptune/Models/CancelOpenCypherQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CancelOpenCypherQueryError](src/AmazonNeptune/Errors/CancelOpenCypherQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelOpenCypherQueryOutput, CancelOpenCypherQueryError&gt;&gt; CancelOpenCypherQueryAsResult(CancelOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExecuteOpenCypherExplainQueryOutput&gt; ExecuteOpenCypherExplainQuery(ExecuteOpenCypherExplainQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes an openCypher explain request. See The openCypher explain feature for more information. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:ReadDataViaQuery IAM action in that cluster. Note that the neptune-db:QueryLanguage:OpenCypher IAM condition key can be used in the policy document to restrict the use of openCypher queries (see Condition keys available in Neptune IAM data-access policy statements).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenCypher.ExecuteOpenCypherExplainQuery(new ExecuteOpenCypherExplainQueryRequest());
    // TODO: Handle 'response' of type ExecuteOpenCypherExplainQueryOutput
}
catch (ApiException<ExecuteOpenCypherExplainQueryError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenCypher.ExecuteOpenCypherExplainQueryAsResult(new ExecuteOpenCypherExplainQueryRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExecuteOpenCypherExplainQueryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteOpenCypherExplainQueryRequest](src/AmazonNeptune/Requests/OpenCypher/ExecuteOpenCypherExplainQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExecuteOpenCypherExplainQueryOutput](src/AmazonNeptune/Models/ExecuteOpenCypherExplainQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ExecuteOpenCypherExplainQueryError](src/AmazonNeptune/Errors/ExecuteOpenCypherExplainQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExecuteOpenCypherExplainQueryOutput, ExecuteOpenCypherExplainQueryError&gt;&gt; ExecuteOpenCypherExplainQueryAsResult(ExecuteOpenCypherExplainQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExecuteOpenCypherQueryOutput&gt; ExecuteOpenCypherQuery(ExecuteOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes an openCypher query. See Accessing the Neptune Graph with openCypher for more information. Neptune supports building graph applications using openCypher, which is currently one of the most popular query languages among developers working with graph databases. Developers, business analysts, and data scientists like openCypher's declarative, SQL-inspired syntax because it provides a familiar structure in which to querying property graphs. The openCypher language was originally developed by Neo4j, then open-sourced in 2015 and contributed to the openCypher project under an Apache 2 open-source license. Note that when invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows one of the following IAM actions in that cluster, depending on the query: neptune-db:ReadDataViaQuery neptune-db:WriteDataViaQuery neptune-db:DeleteDataViaQuery Note also that the neptune-db:QueryLanguage:OpenCypher IAM condition key can be used in the policy document to restrict the use of openCypher queries (see Condition keys available in Neptune IAM data-access policy statements).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenCypher.ExecuteOpenCypherQuery(new ExecuteOpenCypherQueryRequest());
    // TODO: Handle 'response' of type ExecuteOpenCypherQueryOutput
}
catch (ApiException<ExecuteOpenCypherQueryError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenCypher.ExecuteOpenCypherQueryAsResult(new ExecuteOpenCypherQueryRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExecuteOpenCypherQueryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteOpenCypherQueryRequest](src/AmazonNeptune/Requests/OpenCypher/ExecuteOpenCypherQueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExecuteOpenCypherQueryOutput](src/AmazonNeptune/Models/ExecuteOpenCypherQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ExecuteOpenCypherQueryError](src/AmazonNeptune/Errors/ExecuteOpenCypherQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExecuteOpenCypherQueryOutput, ExecuteOpenCypherQueryError&gt;&gt; ExecuteOpenCypherQueryAsResult(ExecuteOpenCypherQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOpenCypherQueryStatusOutput&gt; GetOpenCypherQueryStatus(GetOpenCypherQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the status of a specified openCypher query. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetQueryStatus IAM action in that cluster. Note that the neptune-db:QueryLanguage:OpenCypher IAM condition key can be used in the policy document to restrict the use of openCypher queries (see Condition keys available in Neptune IAM data-access policy statements).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenCypher.GetOpenCypherQueryStatus(new GetOpenCypherQueryStatusRequest
    {
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type GetOpenCypherQueryStatusOutput
}
catch (ApiException<GetOpenCypherQueryStatusError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenCypher.GetOpenCypherQueryStatusAsResult(new GetOpenCypherQueryStatusRequest
{
    QueryId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetOpenCypherQueryStatusOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOpenCypherQueryStatusRequest](src/AmazonNeptune/Requests/OpenCypher/GetOpenCypherQueryStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOpenCypherQueryStatusOutput](src/AmazonNeptune/Models/GetOpenCypherQueryStatusOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetOpenCypherQueryStatusError](src/AmazonNeptune/Errors/GetOpenCypherQueryStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetOpenCypherQueryStatusOutput, GetOpenCypherQueryStatusError&gt;&gt; GetOpenCypherQueryStatusAsResult(GetOpenCypherQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOpenCypherQueriesOutput&gt; ListOpenCypherQueries(ListOpenCypherQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists active openCypher queries. See Neptune openCypher status endpoint for more information. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetQueryStatus IAM action in that cluster. Note that the neptune-db:QueryLanguage:OpenCypher IAM condition key can be used in the policy document to restrict the use of openCypher queries (see Condition keys available in Neptune IAM data-access policy statements).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenCypher.ListOpenCypherQueries(new ListOpenCypherQueriesRequest());
    // TODO: Handle 'response' of type ListOpenCypherQueriesOutput
}
catch (ApiException<ListOpenCypherQueriesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OpenCypher.ListOpenCypherQueriesAsResult(new ListOpenCypherQueriesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListOpenCypherQueriesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOpenCypherQueriesRequest](src/AmazonNeptune/Requests/OpenCypher/ListOpenCypherQueriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOpenCypherQueriesOutput](src/AmazonNeptune/Models/ListOpenCypherQueriesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ListOpenCypherQueriesError](src/AmazonNeptune/Errors/ListOpenCypherQueriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListOpenCypherQueriesOutput, ListOpenCypherQueriesError&gt;&gt; ListOpenCypherQueriesAsResult(ListOpenCypherQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonNeptune/Api/Operations.cs)

<details>
<summary><code>Task AddSourceIdentifierToSubscription(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a source identifier to an existing event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AddSourceIdentifierToSubscription(new AddSourceIdentifierToSubscriptionRequest
    {
        Body = new ActionAddSourceIdentifierToSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
}
catch (ApiException<AddSourceIdentifierToSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AddSourceIdentifierToSubscriptionAsResult(
    new AddSourceIdentifierToSubscriptionRequest
    {
        Body = new ActionAddSourceIdentifierToSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddSourceIdentifierToSubscriptionRequest](src/AmazonNeptune/Requests/Operations/AddSourceIdentifierToSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[AddSourceIdentifierToSubscriptionError](src/AmazonNeptune/Errors/AddSourceIdentifierToSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddSourceIdentifierToSubscriptionError&gt;&gt; AddSourceIdentifierToSubscriptionAsResult(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelIndexRebuildOutput&gt; CancelIndexRebuild(CancelIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an in-progress index rebuild operation. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:CancelIndexRebuild IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CancelIndexRebuild(new CancelIndexRebuildRequest
    {
        RebuildId = "some example string",
    });
    // TODO: Handle 'response' of type CancelIndexRebuildOutput
}
catch (ApiException<CancelIndexRebuildError> ex)
{
    if (ex.Error.TryGetConstraintViolationException(out var error))
    {
        // TODO: Handle 'error' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CancelIndexRebuildAsResult(new CancelIndexRebuildRequest
{
    RebuildId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelIndexRebuildOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConstraintViolationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelIndexRebuildRequest](src/AmazonNeptune/Requests/Operations/CancelIndexRebuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelIndexRebuildOutput](src/AmazonNeptune/Models/CancelIndexRebuildOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CancelIndexRebuildError](src/AmazonNeptune/Errors/CancelIndexRebuildError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelIndexRebuildOutput, CancelIndexRebuildError&gt;&gt; CancelIndexRebuildAsResult(CancelIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopyDbClusterParameterGroup(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies the specified DB cluster parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyDbClusterParameterGroup(new CopyDbClusterParameterGroupRequest
    {
        Body = new ActionCopyDbClusterParameterGroupRequest
        {
            SourceDbClusterParameterGroupIdentifier = "some example string",
            TargetDbClusterParameterGroupIdentifier = "some example string",
            TargetDbClusterParameterGroupDescription = "some example string",
        },
    });
}
catch (ApiException<CopyDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyDbClusterParameterGroupAsResult(new CopyDbClusterParameterGroupRequest
{
    Body = new ActionCopyDbClusterParameterGroupRequest
    {
        SourceDbClusterParameterGroupIdentifier = "some example string",
        TargetDbClusterParameterGroupIdentifier = "some example string",
        TargetDbClusterParameterGroupDescription = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyDbClusterParameterGroupRequest](src/AmazonNeptune/Requests/Operations/CopyDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CopyDbClusterParameterGroupError](src/AmazonNeptune/Errors/CopyDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyDbClusterParameterGroupError&gt;&gt; CopyDbClusterParameterGroupAsResult(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopyDbClusterSnapshot(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies a snapshot of a DB cluster. To copy a DB cluster snapshot from a shared manual DB cluster snapshot, SourceDBClusterSnapshotIdentifier must be the Amazon Resource Name (ARN) of the shared DB cluster snapshot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyDbClusterSnapshot(new CopyDbClusterSnapshotRequest
    {
        Body = new ActionCopyDbClusterSnapshotRequest
        {
            SourceDbClusterSnapshotIdentifier = "some example string",
            TargetDbClusterSnapshotIdentifier = "some example string",
        },
    });
}
catch (ApiException<CopyDbClusterSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyDbClusterSnapshotAsResult(new CopyDbClusterSnapshotRequest
{
    Body = new ActionCopyDbClusterSnapshotRequest
    {
        SourceDbClusterSnapshotIdentifier = "some example string",
        TargetDbClusterSnapshotIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyDbClusterSnapshotRequest](src/AmazonNeptune/Requests/Operations/CopyDbClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CopyDbClusterSnapshotError](src/AmazonNeptune/Errors/CopyDbClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyDbClusterSnapshotError&gt;&gt; CopyDbClusterSnapshotAsResult(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopyDbParameterGroup(CopyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies the specified DB parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyDbParameterGroup(new CopyDbParameterGroupRequest
    {
        Body = new ActionCopyDbParameterGroupRequest
        {
            SourceDbParameterGroupIdentifier = "some example string",
            TargetDbParameterGroupIdentifier = "some example string",
            TargetDbParameterGroupDescription = "some example string",
        },
    });
}
catch (ApiException<CopyDbParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyDbParameterGroupAsResult(new CopyDbParameterGroupRequest
{
    Body = new ActionCopyDbParameterGroupRequest
    {
        SourceDbParameterGroupIdentifier = "some example string",
        TargetDbParameterGroupIdentifier = "some example string",
        TargetDbParameterGroupDescription = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyDbParameterGroupRequest](src/AmazonNeptune/Requests/Operations/CopyDbParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[CopyDbParameterGroupError](src/AmazonNeptune/Errors/CopyDbParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyDbParameterGroupError&gt;&gt; CopyDbParameterGroupAsResult(CopyDbParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbSubnetGroup(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a DB subnet group. The specified database subnet group must not be associated with any DB instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteDbSubnetGroup(new DeleteDbSubnetGroupRequest
    {
        Body = new ActionDeleteDbSubnetGroupRequest { DbSubnetGroupName = "some example string" },
    });
}
catch (ApiException<DeleteDbSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteDbSubnetGroupAsResult(new DeleteDbSubnetGroupRequest
{
    Body = new ActionDeleteDbSubnetGroupRequest { DbSubnetGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbSubnetGroupRequest](src/AmazonNeptune/Requests/Operations/DeleteDbSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DeleteDbSubnetGroupError](src/AmazonNeptune/Errors/DeleteDbSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbSubnetGroupError&gt;&gt; DeleteDbSubnetGroupAsResult(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePropertygraphStatisticsOutput&gt; DeletePropertygraphStatistics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes statistics for Gremlin and openCypher (property graph) data. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:DeleteStatistics IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeletePropertygraphStatistics();
    // TODO: Handle 'response' of type DeletePropertygraphStatisticsOutput
}
catch (ApiException<DeletePropertygraphStatisticsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeletePropertygraphStatisticsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeletePropertygraphStatisticsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePropertygraphStatisticsOutput](src/AmazonNeptune/Models/DeletePropertygraphStatisticsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DeletePropertygraphStatisticsError](src/AmazonNeptune/Errors/DeletePropertygraphStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeletePropertygraphStatisticsOutput, DeletePropertygraphStatisticsError&gt;&gt; DeletePropertygraphStatisticsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterParameters(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the detailed parameter list for a particular DB cluster parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDbClusterParameters(new DescribeDbClusterParametersRequest
    {
        Body = new ActionDescribeDbClusterParametersRequest { DbClusterParameterGroupName = "some example string" },
    });
}
catch (ApiException<DescribeDbClusterParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDbClusterParametersAsResult(new DescribeDbClusterParametersRequest
{
    Body = new ActionDescribeDbClusterParametersRequest { DbClusterParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterParametersRequest](src/AmazonNeptune/Requests/Operations/DescribeDbClusterParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterParametersError](src/AmazonNeptune/Errors/DescribeDbClusterParametersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterParametersError&gt;&gt; DescribeDbClusterParametersAsResult(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterSnapshotAttributes(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DB cluster snapshot attribute names and values for a manual DB cluster snapshot. When sharing snapshots with other Amazon accounts, DescribeDBClusterSnapshotAttributes returns the restore attribute and a list of IDs for the Amazon accounts that are authorized to copy or restore the manual DB cluster snapshot. If all is included in the list of values for the restore attribute, then the manual DB cluster snapshot is public and can be copied or restored by all Amazon accounts. To add or remove access for an Amazon account to copy or restore a manual DB cluster snapshot, or to make the manual DB cluster snapshot public or private, use the ModifyDBClusterSnapshotAttribute API action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDbClusterSnapshotAttributes(new DescribeDbClusterSnapshotAttributesRequest
    {
        Body = new ActionDescribeDbClusterSnapshotAttributesRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
        },
    });
}
catch (ApiException<DescribeDbClusterSnapshotAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDbClusterSnapshotAttributesAsResult(
    new DescribeDbClusterSnapshotAttributesRequest
    {
        Body = new ActionDescribeDbClusterSnapshotAttributesRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterSnapshotAttributesRequest](src/AmazonNeptune/Requests/Operations/DescribeDbClusterSnapshotAttributesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterSnapshotAttributesError](src/AmazonNeptune/Errors/DescribeDbClusterSnapshotAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterSnapshotAttributesError&gt;&gt; DescribeDbClusterSnapshotAttributesAsResult(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbParameters(DescribeDbParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the detailed parameter list for a particular DB parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDbParameters(new DescribeDbParametersRequest
    {
        Body = new ActionDescribeDbParametersRequest { DbParameterGroupName = "some example string" },
    });
}
catch (ApiException<DescribeDbParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDbParametersAsResult(new DescribeDbParametersRequest
{
    Body = new ActionDescribeDbParametersRequest { DbParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbParametersRequest](src/AmazonNeptune/Requests/Operations/DescribeDbParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeDbParametersError](src/AmazonNeptune/Errors/DescribeDbParametersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbParametersError&gt;&gt; DescribeDbParametersAsResult(DescribeDbParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEngineDefaultClusterParameters(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the default engine and system parameter information for the cluster database engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEngineDefaultClusterParameters(new DescribeEngineDefaultClusterParametersRequest
    {
        Body = new ActionDescribeEngineDefaultClusterParametersRequest
        {
            DbParameterGroupFamily = "some example string",
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEngineDefaultClusterParametersAsResult(
    new DescribeEngineDefaultClusterParametersRequest
    {
        Body = new ActionDescribeEngineDefaultClusterParametersRequest
        {
            DbParameterGroupFamily = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEngineDefaultClusterParametersRequest](src/AmazonNeptune/Requests/Operations/DescribeEngineDefaultClusterParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonNeptune/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEngineDefaultClusterParametersAsResult(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEngineDefaultParameters(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the default engine and system parameter information for the specified database engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEngineDefaultParameters(new DescribeEngineDefaultParametersRequest
    {
        Body = new ActionDescribeEngineDefaultParametersRequest { DbParameterGroupFamily = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEngineDefaultParametersAsResult(new DescribeEngineDefaultParametersRequest
{
    Body = new ActionDescribeEngineDefaultParametersRequest { DbParameterGroupFamily = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEngineDefaultParametersRequest](src/AmazonNeptune/Requests/Operations/DescribeEngineDefaultParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonNeptune/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEngineDefaultParametersAsResult(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventCategories(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of categories for all event source types, or, if specified, for a specified source type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEventCategories(new DescribeEventCategoriesRequest
    {
        Body = new ActionDescribeEventCategoriesRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEventCategoriesAsResult(new DescribeEventCategoriesRequest
{
    Body = new ActionDescribeEventCategoriesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventCategoriesRequest](src/AmazonNeptune/Requests/Operations/DescribeEventCategoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonNeptune/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEventCategoriesAsResult(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeOrderableDbInstanceOptions(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of orderable DB instance options for the specified engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeOrderableDbInstanceOptions(new DescribeOrderableDbInstanceOptionsRequest
    {
        Body = new ActionDescribeOrderableDbInstanceOptionsRequest { Engine = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeOrderableDbInstanceOptionsAsResult(
    new DescribeOrderableDbInstanceOptionsRequest
    {
        Body = new ActionDescribeOrderableDbInstanceOptionsRequest { Engine = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrderableDbInstanceOptionsRequest](src/AmazonNeptune/Requests/Operations/DescribeOrderableDbInstanceOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonNeptune/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeOrderableDbInstanceOptionsAsResult(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeValidDbInstanceModifications(DescribeValidDbInstanceModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can call DescribeValidDBInstanceModifications to learn what modifications you can make to your DB instance. You can use this information when you call ModifyDBInstance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeValidDbInstanceModifications(new DescribeValidDbInstanceModificationsRequest
    {
        Body = new ActionDescribeValidDbInstanceModificationsRequest { DbInstanceIdentifier = "some example string" },
    });
}
catch (ApiException<DescribeValidDbInstanceModificationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeValidDbInstanceModificationsAsResult(
    new DescribeValidDbInstanceModificationsRequest
    {
        Body = new ActionDescribeValidDbInstanceModificationsRequest { DbInstanceIdentifier = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeValidDbInstanceModificationsRequest](src/AmazonNeptune/Requests/Operations/DescribeValidDbInstanceModificationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[DescribeValidDbInstanceModificationsError](src/AmazonNeptune/Errors/DescribeValidDbInstanceModificationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeValidDbInstanceModificationsError&gt;&gt; DescribeValidDbInstanceModificationsAsResult(DescribeValidDbInstanceModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExecuteFastResetOutput&gt; ExecuteFastReset(ExecuteFastResetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The fast reset REST API lets you reset a Neptune graph quicky and easily, removing all of its data. Neptune fast reset is a two-step process. First you call ExecuteFastReset with action set to initiateDatabaseReset. This returns a UUID token which you then include when calling ExecuteFastReset again with action set to performDatabaseReset. See Empty an Amazon Neptune DB cluster using the fast reset API. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:ResetDatabase IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ExecuteFastReset(new ExecuteFastResetRequest());
    // TODO: Handle 'response' of type ExecuteFastResetOutput
}
catch (ApiException<ExecuteFastResetError> ex)
{
    if (ex.Error.TryGetConstraintViolationException(out var error))
    {
        // TODO: Handle 'error' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ExecuteFastResetAsResult(new ExecuteFastResetRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ExecuteFastResetOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConstraintViolationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteFastResetRequest](src/AmazonNeptune/Requests/Operations/ExecuteFastResetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExecuteFastResetOutput](src/AmazonNeptune/Models/ExecuteFastResetOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ExecuteFastResetError](src/AmazonNeptune/Errors/ExecuteFastResetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ExecuteFastResetOutput, ExecuteFastResetError&gt;&gt; ExecuteFastResetAsResult(ExecuteFastResetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FailoverDbCluster(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Forces a failover for a DB cluster. A failover for a DB cluster promotes one of the Read Replicas (read-only instances) in the DB cluster to be the primary instance (the cluster writer). Amazon Neptune will automatically fail over to a Read Replica, if one exists, when the primary instance fails. You can force a failover when you want to simulate a failure of a primary instance for testing. Because each instance in a DB cluster has its own endpoint address, you will need to clean up and re-establish any existing connections that use those endpoint addresses when the failover is complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.FailoverDbCluster(new FailoverDbClusterRequest
    {
        Body = new ActionFailoverDbClusterRequest(),
    });
}
catch (ApiException<FailoverDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.FailoverDbClusterAsResult(new FailoverDbClusterRequest
{
    Body = new ActionFailoverDbClusterRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FailoverDbClusterRequest](src/AmazonNeptune/Requests/Operations/FailoverDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[FailoverDbClusterError](src/AmazonNeptune/Errors/FailoverDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, FailoverDbClusterError&gt;&gt; FailoverDbClusterAsResult(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FailoverGlobalCluster(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates the failover process for a Neptune global database. A failover for a Neptune global database promotes one of secondary read-only DB clusters to be the primary DB cluster and demotes the primary DB cluster to being a secondary (read-only) DB cluster. In other words, the role of the current primary DB cluster and the selected target secondary DB cluster are switched. The selected secondary DB cluster assumes full read/write capabilities for the Neptune global database. This action applies only to Neptune global databases. This action is only intended for use on healthy Neptune global databases with healthy Neptune DB clusters and no region-wide outages, to test disaster recovery scenarios or to reconfigure the global database topology.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.FailoverGlobalCluster(new FailoverGlobalClusterRequest
    {
        Body = new ActionFailoverGlobalClusterRequest
        {
            GlobalClusterIdentifier = "some example string",
            TargetDbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<FailoverGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.FailoverGlobalClusterAsResult(new FailoverGlobalClusterRequest
{
    Body = new ActionFailoverGlobalClusterRequest
    {
        GlobalClusterIdentifier = "some example string",
        TargetDbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FailoverGlobalClusterRequest](src/AmazonNeptune/Requests/Operations/FailoverGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[FailoverGlobalClusterError](src/AmazonNeptune/Errors/FailoverGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, FailoverGlobalClusterError&gt;&gt; FailoverGlobalClusterAsResult(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGraphSummaryOutput&gt; GetGraphSummary(GetGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a graph summary for a property graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetGraphSummary(new GetGraphSummaryRequest
    {
        GraphIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetGraphSummaryOutput
}
catch (ApiException<GetGraphSummaryError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetGraphSummaryAsResult(new GetGraphSummaryRequest
{
    GraphIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGraphSummaryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGraphSummaryRequest](src/AmazonNeptune/Requests/Operations/GetGraphSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGraphSummaryOutput](src/AmazonNeptune/Models/GetGraphSummaryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetGraphSummaryError](src/AmazonNeptune/Errors/GetGraphSummaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGraphSummaryOutput, GetGraphSummaryError&gt;&gt; GetGraphSummaryAsResult(GetGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPropertygraphSummaryOutput&gt; GetPropertygraphSummary(GetPropertygraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a graph summary for a property graph. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetGraphSummary IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPropertygraphSummary(new GetPropertygraphSummaryRequest());
    // TODO: Handle 'response' of type GetPropertygraphSummaryOutput
}
catch (ApiException<GetPropertygraphSummaryError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetPropertygraphSummaryAsResult(new GetPropertygraphSummaryRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetPropertygraphSummaryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPropertygraphSummaryRequest](src/AmazonNeptune/Requests/Operations/GetPropertygraphSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPropertygraphSummaryOutput](src/AmazonNeptune/Models/GetPropertygraphSummaryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetPropertygraphSummaryError](src/AmazonNeptune/Errors/GetPropertygraphSummaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetPropertygraphSummaryOutput, GetPropertygraphSummaryError&gt;&gt; GetPropertygraphSummaryAsResult(GetPropertygraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRdfGraphSummaryOutput&gt; GetRdfGraphSummary(GetRdfGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a graph summary for an RDF graph. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetGraphSummary IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRdfGraphSummary(new GetRdfGraphSummaryRequest());
    // TODO: Handle 'response' of type GetRdfGraphSummaryOutput
}
catch (ApiException<GetRdfGraphSummaryError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetRdfGraphSummaryAsResult(new GetRdfGraphSummaryRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRdfGraphSummaryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRdfGraphSummaryRequest](src/AmazonNeptune/Requests/Operations/GetRdfGraphSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRdfGraphSummaryOutput](src/AmazonNeptune/Models/GetRdfGraphSummaryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetRdfGraphSummaryError](src/AmazonNeptune/Errors/GetRdfGraphSummaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRdfGraphSummaryOutput, GetRdfGraphSummaryError&gt;&gt; GetRdfGraphSummaryAsResult(GetRdfGraphSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbClusterSnapshotAttribute(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an attribute and values to, or removes an attribute and values from, a manual DB cluster snapshot. To share a manual DB cluster snapshot with other Amazon accounts, specify restore as the AttributeName and use the ValuesToAdd parameter to add a list of IDs of the Amazon accounts that are authorized to restore the manual DB cluster snapshot. Use the value all to make the manual DB cluster snapshot public, which means that it can be copied or restored by all Amazon accounts. Do not add the all value for any manual DB cluster snapshots that contain private information that you don't want available to all Amazon accounts. If a manual DB cluster snapshot is encrypted, it can be shared, but only by specifying a list of authorized Amazon account IDs for the ValuesToAdd parameter. You can't use all as a value for that parameter in this case. To view which Amazon accounts have access to copy or restore a manual DB cluster snapshot, or whether a manual DB cluster snapshot public or private, use the DescribeDBClusterSnapshotAttributes API action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyDbClusterSnapshotAttribute(new ModifyDbClusterSnapshotAttributeRequest
    {
        Body = new ActionModifyDbClusterSnapshotAttributeRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
            AttributeName = "some example string",
        },
    });
}
catch (ApiException<ModifyDbClusterSnapshotAttributeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyDbClusterSnapshotAttributeAsResult(
    new ModifyDbClusterSnapshotAttributeRequest
    {
        Body = new ActionModifyDbClusterSnapshotAttributeRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
            AttributeName = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterSnapshotAttributeRequest](src/AmazonNeptune/Requests/Operations/ModifyDbClusterSnapshotAttributeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ModifyDbClusterSnapshotAttributeError](src/AmazonNeptune/Errors/ModifyDbClusterSnapshotAttributeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbClusterSnapshotAttributeError&gt;&gt; ModifyDbClusterSnapshotAttributeAsResult(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbSubnetGroup(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing DB subnet group. DB subnet groups must contain at least one subnet in at least two AZs in the Amazon Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyDbSubnetGroup(new ModifyDbSubnetGroupRequest
    {
        Body = new ActionModifyDbSubnetGroupRequest
        {
            DbSubnetGroupName = "some example string",
            SubnetIds = ["some example string"],
        },
    });
}
catch (ApiException<ModifyDbSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyDbSubnetGroupAsResult(new ModifyDbSubnetGroupRequest
{
    Body = new ActionModifyDbSubnetGroupRequest
    {
        DbSubnetGroupName = "some example string",
        SubnetIds = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbSubnetGroupRequest](src/AmazonNeptune/Requests/Operations/ModifyDbSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ModifyDbSubnetGroupError](src/AmazonNeptune/Errors/ModifyDbSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbSubnetGroupError&gt;&gt; ModifyDbSubnetGroupAsResult(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PromoteReadReplicaDbCluster(PromoteReadReplicaDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Not supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PromoteReadReplicaDbCluster(new PromoteReadReplicaDbClusterRequest
    {
        Body = new ActionPromoteReadReplicaDbClusterRequest { DbClusterIdentifier = "some example string" },
    });
}
catch (ApiException<PromoteReadReplicaDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PromoteReadReplicaDbClusterAsResult(new PromoteReadReplicaDbClusterRequest
{
    Body = new ActionPromoteReadReplicaDbClusterRequest { DbClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PromoteReadReplicaDbClusterRequest](src/AmazonNeptune/Requests/Operations/PromoteReadReplicaDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[PromoteReadReplicaDbClusterError](src/AmazonNeptune/Errors/PromoteReadReplicaDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PromoteReadReplicaDbClusterError&gt;&gt; PromoteReadReplicaDbClusterAsResult(PromoteReadReplicaDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootDbInstance(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You might need to reboot your DB instance, usually for maintenance reasons. For example, if you make certain modifications, or if you change the DB parameter group associated with the DB instance, you must reboot the instance for the changes to take effect. Rebooting a DB instance restarts the database engine service. Rebooting a DB instance results in a momentary outage, during which the DB instance status is set to rebooting.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RebootDbInstance(new RebootDbInstanceRequest
    {
        Body = new ActionRebootDbInstanceRequest { DbInstanceIdentifier = "some example string" },
    });
}
catch (ApiException<RebootDbInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RebootDbInstanceAsResult(new RebootDbInstanceRequest
{
    Body = new ActionRebootDbInstanceRequest { DbInstanceIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootDbInstanceRequest](src/AmazonNeptune/Requests/Operations/RebootDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RebootDbInstanceError](src/AmazonNeptune/Errors/RebootDbInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RebootDbInstanceError&gt;&gt; RebootDbInstanceAsResult(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveFromGlobalCluster(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches a Neptune DB cluster from a Neptune global database. A secondary cluster becomes a normal standalone cluster with read-write capability instead of being read-only, and no longer receives data from the primary cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveFromGlobalCluster(new RemoveFromGlobalClusterRequest
    {
        Body = new ActionRemoveFromGlobalClusterRequest
        {
            GlobalClusterIdentifier = "some example string",
            DbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<RemoveFromGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveFromGlobalClusterAsResult(new RemoveFromGlobalClusterRequest
{
    Body = new ActionRemoveFromGlobalClusterRequest
    {
        GlobalClusterIdentifier = "some example string",
        DbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveFromGlobalClusterRequest](src/AmazonNeptune/Requests/Operations/RemoveFromGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RemoveFromGlobalClusterError](src/AmazonNeptune/Errors/RemoveFromGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveFromGlobalClusterError&gt;&gt; RemoveFromGlobalClusterAsResult(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveSourceIdentifierFromSubscription(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source identifier from an existing event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveSourceIdentifierFromSubscription(new RemoveSourceIdentifierFromSubscriptionRequest
    {
        Body = new ActionRemoveSourceIdentifierFromSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
}
catch (ApiException<RemoveSourceIdentifierFromSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveSourceIdentifierFromSubscriptionAsResult(
    new RemoveSourceIdentifierFromSubscriptionRequest
    {
        Body = new ActionRemoveSourceIdentifierFromSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveSourceIdentifierFromSubscriptionRequest](src/AmazonNeptune/Requests/Operations/RemoveSourceIdentifierFromSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RemoveSourceIdentifierFromSubscriptionError](src/AmazonNeptune/Errors/RemoveSourceIdentifierFromSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveSourceIdentifierFromSubscriptionError&gt;&gt; RemoveSourceIdentifierFromSubscriptionAsResult(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes metadata tags from an Amazon Neptune resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveTagsFromResource(new RemoveTagsFromResourceRequest
    {
        Body = new ActionRemoveTagsFromResourceRequest
        {
            ResourceName = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<RemoveTagsFromResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveTagsFromResourceAsResult(new RemoveTagsFromResourceRequest
{
    Body = new ActionRemoveTagsFromResourceRequest
    {
        ResourceName = "some example string",
        TagKeys = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromResourceRequest](src/AmazonNeptune/Requests/Operations/RemoveTagsFromResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromResourceError](src/AmazonNeptune/Errors/RemoveTagsFromResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsFromResourceError&gt;&gt; RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartGraphOutput&gt; StartGraph(StartGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specific graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartGraph(new StartGraphRequest
    {
        GraphIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartGraphOutput
}
catch (ApiException<StartGraphError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartGraphAsResult(new StartGraphRequest
{
    GraphIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartGraphOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartGraphRequest](src/AmazonNeptune/Requests/Operations/StartGraphRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartGraphOutput](src/AmazonNeptune/Models/StartGraphOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[StartGraphError](src/AmazonNeptune/Errors/StartGraphError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartGraphOutput, StartGraphError&gt;&gt; StartGraphAsResult(StartGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopGraphOutput&gt; StopGraph(StopGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the specific graph.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopGraph(new StopGraphRequest { GraphIdentifier = "some example string" });
    // TODO: Handle 'response' of type StopGraphOutput
}
catch (ApiException<StopGraphError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopGraphAsResult(new StopGraphRequest
{
    GraphIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopGraphOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopGraphRequest](src/AmazonNeptune/Requests/Operations/StopGraphRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopGraphOutput](src/AmazonNeptune/Models/StopGraphOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[StopGraphError](src/AmazonNeptune/Errors/StopGraphError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopGraphOutput, StopGraphError&gt;&gt; StopGraphAsResult(StopGraphRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SwitchoverGlobalCluster(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Switches over the specified secondary DB cluster to be the new primary DB cluster in the global database cluster. Switchover operations were previously called "managed planned failovers." Promotes the specified secondary cluster to assume full read/write capabilities and demotes the current primary cluster to a secondary (read-only) cluster, maintaining the original replication topology. All secondary clusters are synchronized with the primary at the beginning of the process so the new primary continues operations for the global database without losing any data. Your database is unavailable for a short time while the primary and selected secondary clusters are assuming their new roles. This operation is intended for controlled environments, for operations such as "regional rotation" or to fall back to the original primary after a global database failover.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SwitchoverGlobalCluster(new SwitchoverGlobalClusterRequest
    {
        Body = new ActionSwitchoverGlobalClusterRequest
        {
            GlobalClusterIdentifier = "some example string",
            TargetDbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<SwitchoverGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SwitchoverGlobalClusterAsResult(new SwitchoverGlobalClusterRequest
{
    Body = new ActionSwitchoverGlobalClusterRequest
    {
        GlobalClusterIdentifier = "some example string",
        TargetDbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SwitchoverGlobalClusterRequest](src/AmazonNeptune/Requests/Operations/SwitchoverGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[SwitchoverGlobalClusterError](src/AmazonNeptune/Errors/SwitchoverGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SwitchoverGlobalClusterError&gt;&gt; SwitchoverGlobalClusterAsResult(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TagResourceAsResult(new TagResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonNeptune/Requests/Operations/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonNeptune/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionAmazonNeptuneExporttasksApi(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionAmazonNeptuneExporttasksApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonNeptune/Requests/Operations/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonNeptune/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Storage

> Source: [Storage](src/AmazonNeptune/Api/Storage.cs)

<details>
<summary><code>Task&lt;GetIndexRebuildStatusOutput&gt; GetIndexRebuildStatus(GetIndexRebuildStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the status of an index rebuild operation. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetIndexRebuildStatus IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Storage.GetIndexRebuildStatus(new GetIndexRebuildStatusRequest
    {
        RebuildId = "some example string",
    });
    // TODO: Handle 'response' of type GetIndexRebuildStatusOutput
}
catch (ApiException<GetIndexRebuildStatusError> ex)
{
    if (ex.Error.TryGetConstraintViolationException(out var error))
    {
        // TODO: Handle 'error' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Storage.GetIndexRebuildStatusAsResult(new GetIndexRebuildStatusRequest
{
    RebuildId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetIndexRebuildStatusOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConstraintViolationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIndexRebuildStatusRequest](src/AmazonNeptune/Requests/Storage/GetIndexRebuildStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIndexRebuildStatusOutput](src/AmazonNeptune/Models/GetIndexRebuildStatusOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetIndexRebuildStatusError](src/AmazonNeptune/Errors/GetIndexRebuildStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetIndexRebuildStatusOutput, GetIndexRebuildStatusError&gt;&gt; GetIndexRebuildStatusAsResult(GetIndexRebuildStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStorageOutput&gt; GetStorageInfo(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves storage information for the Neptune database instance, including approximate total storage used and per-category size and entry counts. Storage categories include: Quad indexes - the indexes that store graph data, for both RDF (SPARQL) and Property Graph (Gremlin/openCypher) models. Dictionaries - the term dictionaries, including total dictionary storage and the portion used by blob (large value) entries. Undo logs - the undo logs, reported as a total size and the number of entries in the undo log list. Streams - the change-log streams. Schema - the schema. DFE statistics - the DFE engine statistics. System metadata - internal system metadata. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:GetStorageInfo IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Storage.GetStorageInfo();
    // TODO: Handle 'response' of type GetStorageOutput
}
catch (ApiException<GetStorageInfoError> ex)
{
    if (ex.Error.TryGetConstraintViolationException(out var error))
    {
        // TODO: Handle 'error' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Storage.GetStorageInfoAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStorageOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConstraintViolationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStorageOutput](src/AmazonNeptune/Models/GetStorageOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[GetStorageInfoError](src/AmazonNeptune/Errors/GetStorageInfoError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStorageOutput, GetStorageInfoError&gt;&gt; GetStorageInfoAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIndexRebuildsOutput&gt; ListIndexRebuilds(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all index rebuild operation identifiers. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:ListIndexRebuilds IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Storage.ListIndexRebuilds();
    // TODO: Handle 'response' of type ListIndexRebuildsOutput
}
catch (ApiException<ListIndexRebuildsError> ex)
{
    if (ex.Error.TryGetConstraintViolationException(out var error))
    {
        // TODO: Handle 'error' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Storage.ListIndexRebuildsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIndexRebuildsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConstraintViolationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIndexRebuildsOutput](src/AmazonNeptune/Models/ListIndexRebuildsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[ListIndexRebuildsError](src/AmazonNeptune/Errors/ListIndexRebuildsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIndexRebuildsOutput, ListIndexRebuildsError&gt;&gt; ListIndexRebuildsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartIndexRebuildOutput&gt; StartIndexRebuild(StartIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates an index rebuild operation to optimize storage and improve query performance. The rebuild operation reorganizes index to reclaim space and improve efficiency. When invoking this operation in a Neptune cluster that has IAM authentication enabled, the IAM user or role making the request must have a policy attached that allows the neptune-db:StartIndexRebuild IAM action in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Storage.StartIndexRebuild(new StartIndexRebuildRequest());
    // TODO: Handle 'response' of type StartIndexRebuildOutput
}
catch (ApiException<StartIndexRebuildError> ex)
{
    if (ex.Error.TryGetConstraintViolationException(out var error))
    {
        // TODO: Handle 'error' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Storage.StartIndexRebuildAsResult(new StartIndexRebuildRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartIndexRebuildOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConstraintViolationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConstraintViolationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartIndexRebuildRequest](src/AmazonNeptune/Requests/Storage/StartIndexRebuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartIndexRebuildOutput](src/AmazonNeptune/Models/StartIndexRebuildOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonNeptune/Core/Exceptions/ApiException.cs)&lt;[StartIndexRebuildError](src/AmazonNeptune/Errors/StartIndexRebuildError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartIndexRebuildOutput, StartIndexRebuildError&gt;&gt; StartIndexRebuildAsResult(StartIndexRebuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

