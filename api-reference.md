# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonMediaconnectClient](src/AmazonMediaconnect/AmazonMediaconnectClient.cs)

## Bridges

> Source: [Bridges](src/AmazonMediaconnect/Api/Bridges.cs)

<details>
<summary><code>Task&lt;AddBridgeOutputsResponse&gt; AddBridgeOutputs(AddBridgeOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds outputs to an existing bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.AddBridgeOutputs(new AddBridgeOutputsRequest
    {
        BridgeArn = "some example string",
    });
    // TODO: Handle 'response' of type AddBridgeOutputsResponse
}
catch (ApiException<AddBridgeOutputsError> ex)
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
var result = await client.Bridges.AddBridgeOutputsAsResult(new AddBridgeOutputsRequest
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddBridgeOutputsResponse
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

<code>[AddBridgeOutputsRequest](src/AmazonMediaconnect/Requests/Bridges/AddBridgeOutputsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddBridgeOutputsResponse](src/AmazonMediaconnect/Models/AddBridgeOutputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddBridgeOutputsError](src/AmazonMediaconnect/Errors/AddBridgeOutputsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddBridgeOutputsResponse, AddBridgeOutputsError&gt;&gt; AddBridgeOutputsAsResult(AddBridgeOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddBridgeSourcesResponse&gt; AddBridgeSources(AddBridgeSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds sources to an existing bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.AddBridgeSources(new AddBridgeSourcesRequest
    {
        BridgeArn = "some example string",
    });
    // TODO: Handle 'response' of type AddBridgeSourcesResponse
}
catch (ApiException<AddBridgeSourcesError> ex)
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
var result = await client.Bridges.AddBridgeSourcesAsResult(new AddBridgeSourcesRequest
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddBridgeSourcesResponse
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

<code>[AddBridgeSourcesRequest](src/AmazonMediaconnect/Requests/Bridges/AddBridgeSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddBridgeSourcesResponse](src/AmazonMediaconnect/Models/AddBridgeSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddBridgeSourcesError](src/AmazonMediaconnect/Errors/AddBridgeSourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddBridgeSourcesResponse, AddBridgeSourcesError&gt;&gt; AddBridgeSourcesAsResult(AddBridgeSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateBridgeResponse&gt; CreateBridge(CreateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new bridge. The request must include one source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.CreateBridge(new CreateBridgeRequest());
    // TODO: Handle 'response' of type CreateBridgeResponse
}
catch (ApiException<CreateBridgeError> ex)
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
var result = await client.Bridges.CreateBridgeAsResult(new CreateBridgeRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateBridgeResponse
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

<code>[CreateBridgeRequest](src/AmazonMediaconnect/Requests/Bridges/CreateBridgeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBridgeResponse](src/AmazonMediaconnect/Models/CreateBridgeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[CreateBridgeError](src/AmazonMediaconnect/Errors/CreateBridgeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateBridgeResponse, CreateBridgeError&gt;&gt; CreateBridgeAsResult(CreateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteBridgeResponse&gt; DeleteBridge(DeleteBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a bridge. Before you can delete a bridge, you must stop the bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.DeleteBridge(new DeleteBridgeRequest { BridgeArn = "some example string" });
    // TODO: Handle 'response' of type DeleteBridgeResponse
}
catch (ApiException<DeleteBridgeError> ex)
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
var result = await client.Bridges.DeleteBridgeAsResult(new DeleteBridgeRequest { BridgeArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteBridgeResponse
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

<code>[DeleteBridgeRequest](src/AmazonMediaconnect/Requests/Bridges/DeleteBridgeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteBridgeResponse](src/AmazonMediaconnect/Models/DeleteBridgeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeleteBridgeError](src/AmazonMediaconnect/Errors/DeleteBridgeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteBridgeResponse, DeleteBridgeError&gt;&gt; DeleteBridgeAsResult(DeleteBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeBridgeResponse&gt; DescribeBridge(DescribeBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of a bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.DescribeBridge(new DescribeBridgeRequest { BridgeArn = "some example string" });
    // TODO: Handle 'response' of type DescribeBridgeResponse
}
catch (ApiException<DescribeBridgeError> ex)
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
var result = await client.Bridges.DescribeBridgeAsResult(new DescribeBridgeRequest
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeBridgeResponse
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

<code>[DescribeBridgeRequest](src/AmazonMediaconnect/Requests/Bridges/DescribeBridgeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeBridgeResponse](src/AmazonMediaconnect/Models/DescribeBridgeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeBridgeError](src/AmazonMediaconnect/Errors/DescribeBridgeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeBridgeResponse, DescribeBridgeError&gt;&gt; DescribeBridgeAsResult(DescribeBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBridgesResponse&gt; ListBridges(ListBridgesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of bridges that are associated with this account and an optionally specified Amazon Resource Name (ARN). This request returns a paginated result.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.ListBridges(new ListBridgesRequest());
    // TODO: Handle 'response' of type ListBridgesResponse
}
catch (ApiException<ListBridgesError> ex)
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
var result = await client.Bridges.ListBridgesAsResult(new ListBridgesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBridgesResponse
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

<code>[ListBridgesRequest](src/AmazonMediaconnect/Requests/Bridges/ListBridgesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBridgesResponse](src/AmazonMediaconnect/Models/ListBridgesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListBridgesError](src/AmazonMediaconnect/Errors/ListBridgesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBridgesResponse, ListBridgesError&gt;&gt; ListBridgesAsResult(ListBridgesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveBridgeOutputResponse&gt; RemoveBridgeOutput(RemoveBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an output from a bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.RemoveBridgeOutput(new RemoveBridgeOutputRequest
    {
        BridgeArn = "some example string",
        OutputName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveBridgeOutputResponse
}
catch (ApiException<RemoveBridgeOutputError> ex)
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
var result = await client.Bridges.RemoveBridgeOutputAsResult(new RemoveBridgeOutputRequest
{
    BridgeArn = "some example string",
    OutputName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveBridgeOutputResponse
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

<code>[RemoveBridgeOutputRequest](src/AmazonMediaconnect/Requests/Bridges/RemoveBridgeOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveBridgeOutputResponse](src/AmazonMediaconnect/Models/RemoveBridgeOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveBridgeOutputError](src/AmazonMediaconnect/Errors/RemoveBridgeOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveBridgeOutputResponse, RemoveBridgeOutputError&gt;&gt; RemoveBridgeOutputAsResult(RemoveBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveBridgeSourceResponse&gt; RemoveBridgeSource(RemoveBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source from a bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.RemoveBridgeSource(new RemoveBridgeSourceRequest
    {
        BridgeArn = "some example string",
        SourceName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveBridgeSourceResponse
}
catch (ApiException<RemoveBridgeSourceError> ex)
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
var result = await client.Bridges.RemoveBridgeSourceAsResult(new RemoveBridgeSourceRequest
{
    BridgeArn = "some example string",
    SourceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveBridgeSourceResponse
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

<code>[RemoveBridgeSourceRequest](src/AmazonMediaconnect/Requests/Bridges/RemoveBridgeSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveBridgeSourceResponse](src/AmazonMediaconnect/Models/RemoveBridgeSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveBridgeSourceError](src/AmazonMediaconnect/Errors/RemoveBridgeSourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveBridgeSourceResponse, RemoveBridgeSourceError&gt;&gt; RemoveBridgeSourceAsResult(RemoveBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeResponse&gt; UpdateBridge(UpdateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.UpdateBridge(new UpdateBridgeRequest { BridgeArn = "some example string" });
    // TODO: Handle 'response' of type UpdateBridgeResponse
}
catch (ApiException<UpdateBridgeError> ex)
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
var result = await client.Bridges.UpdateBridgeAsResult(new UpdateBridgeRequest { BridgeArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeResponse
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

<code>[UpdateBridgeRequest](src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeResponse](src/AmazonMediaconnect/Models/UpdateBridgeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeError](src/AmazonMediaconnect/Errors/UpdateBridgeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeResponse, UpdateBridgeError&gt;&gt; UpdateBridgeAsResult(UpdateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeOutputResponse&gt; UpdateBridgeOutput(UpdateBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing bridge output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.UpdateBridgeOutput(new UpdateBridgeOutputRequest
    {
        BridgeArn = "some example string",
        OutputName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBridgeOutputResponse
}
catch (ApiException<UpdateBridgeOutputError> ex)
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
var result = await client.Bridges.UpdateBridgeOutputAsResult(new UpdateBridgeOutputRequest
{
    BridgeArn = "some example string",
    OutputName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeOutputResponse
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

<code>[UpdateBridgeOutputRequest](src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeOutputResponse](src/AmazonMediaconnect/Models/UpdateBridgeOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeOutputError](src/AmazonMediaconnect/Errors/UpdateBridgeOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeOutputResponse, UpdateBridgeOutputError&gt;&gt; UpdateBridgeOutputAsResult(UpdateBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeSourceResponse&gt; UpdateBridgeSource(UpdateBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing bridge source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.UpdateBridgeSource(new UpdateBridgeSourceRequest
    {
        BridgeArn = "some example string",
        SourceName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBridgeSourceResponse
}
catch (ApiException<UpdateBridgeSourceError> ex)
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
var result = await client.Bridges.UpdateBridgeSourceAsResult(new UpdateBridgeSourceRequest
{
    BridgeArn = "some example string",
    SourceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeSourceResponse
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

<code>[UpdateBridgeSourceRequest](src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeSourceResponse](src/AmazonMediaconnect/Models/UpdateBridgeSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeSourceError](src/AmazonMediaconnect/Errors/UpdateBridgeSourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeSourceResponse, UpdateBridgeSourceError&gt;&gt; UpdateBridgeSourceAsResult(UpdateBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeStateResponse&gt; UpdateBridgeState(UpdateBridgeStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the bridge state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Bridges.UpdateBridgeState(new UpdateBridgeStateRequest
    {
        BridgeArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBridgeStateResponse
}
catch (ApiException<UpdateBridgeStateError> ex)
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
var result = await client.Bridges.UpdateBridgeStateAsResult(new UpdateBridgeStateRequest
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeStateResponse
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

<code>[UpdateBridgeStateRequest](src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeStateResponse](src/AmazonMediaconnect/Models/UpdateBridgeStateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeStateError](src/AmazonMediaconnect/Errors/UpdateBridgeStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeStateResponse, UpdateBridgeStateError&gt;&gt; UpdateBridgeStateAsResult(UpdateBridgeStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DestinationendpointApi

> Source: [DestinationendpointApi](src/AmazonMediaconnect/Api/DestinationendpointApi.cs)

<details>
<summary><code>Task&lt;BatchGetDestinationEndpointResponse&gt; BatchGetDestinationEndpoint(BatchGetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple destination endpoints in a single request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DestinationendpointApi.BatchGetDestinationEndpoint(
        new BatchGetDestinationEndpointRequest { Arns = ["some example string"] });
    // TODO: Handle 'response' of type BatchGetDestinationEndpointResponse
}
catch (ApiException<BatchGetDestinationEndpointApiError> ex)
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
var result = await client.DestinationendpointApi.BatchGetDestinationEndpointAsResult(
    new BatchGetDestinationEndpointRequest { Arns = ["some example string"] });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetDestinationEndpointResponse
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

<code>[BatchGetDestinationEndpointRequest](src/AmazonMediaconnect/Requests/DestinationendpointApi/BatchGetDestinationEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetDestinationEndpointResponse](src/AmazonMediaconnect/Models/BatchGetDestinationEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetDestinationEndpointApiError](src/AmazonMediaconnect/Errors/BatchGetDestinationEndpointApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetDestinationEndpointResponse, BatchGetDestinationEndpointApiError&gt;&gt; BatchGetDestinationEndpointAsResult(BatchGetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeregisterDestinationEndpointResponse&gt; DeregisterDestinationEndpoint(DeregisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters a destination endpoint from MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DestinationendpointApi.DeregisterDestinationEndpoint(
        new DeregisterDestinationEndpointRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type DeregisterDestinationEndpointResponse
}
catch (ApiException<DeregisterDestinationEndpointError> ex)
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
var result = await client.DestinationendpointApi.DeregisterDestinationEndpointAsResult(
    new DeregisterDestinationEndpointRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeregisterDestinationEndpointResponse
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

<code>[DeregisterDestinationEndpointRequest](src/AmazonMediaconnect/Requests/DestinationendpointApi/DeregisterDestinationEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeregisterDestinationEndpointResponse](src/AmazonMediaconnect/Models/DeregisterDestinationEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeregisterDestinationEndpointError](src/AmazonMediaconnect/Errors/DeregisterDestinationEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeregisterDestinationEndpointResponse, DeregisterDestinationEndpointError&gt;&gt; DeregisterDestinationEndpointAsResult(DeregisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDestinationEndpointResponse&gt; GetDestinationEndpoint(GetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a destination endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DestinationendpointApi.GetDestinationEndpoint(new GetDestinationEndpointRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetDestinationEndpointResponse
}
catch (ApiException<GetDestinationEndpointError> ex)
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
var result = await client.DestinationendpointApi.GetDestinationEndpointAsResult(new GetDestinationEndpointRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDestinationEndpointResponse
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

<code>[GetDestinationEndpointRequest](src/AmazonMediaconnect/Requests/DestinationendpointApi/GetDestinationEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDestinationEndpointResponse](src/AmazonMediaconnect/Models/GetDestinationEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetDestinationEndpointError](src/AmazonMediaconnect/Errors/GetDestinationEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDestinationEndpointResponse, GetDestinationEndpointError&gt;&gt; GetDestinationEndpointAsResult(GetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDestinationEndpointsResponse&gt; ListDestinationEndpoints(ListDestinationEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the destination endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DestinationendpointApi.ListDestinationEndpoints(new ListDestinationEndpointsRequest());
    // TODO: Handle 'response' of type ListDestinationEndpointsResponse
}
catch (ApiException<ListDestinationEndpointsError> ex)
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
var result = await client.DestinationendpointApi.ListDestinationEndpointsAsResult(
    new ListDestinationEndpointsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDestinationEndpointsResponse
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

<code>[ListDestinationEndpointsRequest](src/AmazonMediaconnect/Requests/DestinationendpointApi/ListDestinationEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDestinationEndpointsResponse](src/AmazonMediaconnect/Models/ListDestinationEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListDestinationEndpointsError](src/AmazonMediaconnect/Errors/ListDestinationEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDestinationEndpointsResponse, ListDestinationEndpointsError&gt;&gt; ListDestinationEndpointsAsResult(ListDestinationEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterDestinationEndpointResponse&gt; RegisterDestinationEndpoint(RegisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a new destination endpoint in MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DestinationendpointApi.RegisterDestinationEndpoint(
        new RegisterDestinationEndpointRequest());
    // TODO: Handle 'response' of type RegisterDestinationEndpointResponse
}
catch (ApiException<RegisterDestinationEndpointError> ex)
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
var result = await client.DestinationendpointApi.RegisterDestinationEndpointAsResult(
    new RegisterDestinationEndpointRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterDestinationEndpointResponse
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

<code>[RegisterDestinationEndpointRequest](src/AmazonMediaconnect/Requests/DestinationendpointApi/RegisterDestinationEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterDestinationEndpointResponse](src/AmazonMediaconnect/Models/RegisterDestinationEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RegisterDestinationEndpointError](src/AmazonMediaconnect/Errors/RegisterDestinationEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterDestinationEndpointResponse, RegisterDestinationEndpointError&gt;&gt; RegisterDestinationEndpointAsResult(RegisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDestinationEndpointResponse&gt; UpdateDestinationEndpoint(UpdateDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a destination endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DestinationendpointApi.UpdateDestinationEndpoint(new UpdateDestinationEndpointRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDestinationEndpointResponse
}
catch (ApiException<UpdateDestinationEndpointError> ex)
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
var result = await client.DestinationendpointApi.UpdateDestinationEndpointAsResult(new UpdateDestinationEndpointRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDestinationEndpointResponse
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

<code>[UpdateDestinationEndpointRequest](src/AmazonMediaconnect/Requests/DestinationendpointApi/UpdateDestinationEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDestinationEndpointResponse](src/AmazonMediaconnect/Models/UpdateDestinationEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateDestinationEndpointError](src/AmazonMediaconnect/Errors/UpdateDestinationEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDestinationEndpointResponse, UpdateDestinationEndpointError&gt;&gt; UpdateDestinationEndpointAsResult(UpdateDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Entitlements

> Source: [Entitlements](src/AmazonMediaconnect/Api/Entitlements.cs)

<details>
<summary><code>Task&lt;GrantFlowEntitlementsResponse&gt; GrantFlowEntitlements(GrantFlowEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Grants entitlements to an existing flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Entitlements.GrantFlowEntitlements(new GrantFlowEntitlementsRequest
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type GrantFlowEntitlementsResponse
}
catch (ApiException<GrantFlowEntitlementsError> ex)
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
var result = await client.Entitlements.GrantFlowEntitlementsAsResult(new GrantFlowEntitlementsRequest
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GrantFlowEntitlementsResponse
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

<code>[GrantFlowEntitlementsRequest](src/AmazonMediaconnect/Requests/Entitlements/GrantFlowEntitlementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GrantFlowEntitlementsResponse](src/AmazonMediaconnect/Models/GrantFlowEntitlementsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GrantFlowEntitlementsError](src/AmazonMediaconnect/Errors/GrantFlowEntitlementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GrantFlowEntitlementsResponse, GrantFlowEntitlementsError&gt;&gt; GrantFlowEntitlementsAsResult(GrantFlowEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEntitlementsResponse&gt; ListEntitlements(ListEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of all entitlements that have been granted to this account. This request returns 20 results per page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Entitlements.ListEntitlements(new ListEntitlementsRequest());
    // TODO: Handle 'response' of type ListEntitlementsResponse
}
catch (ApiException<ListEntitlementsError> ex)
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
var result = await client.Entitlements.ListEntitlementsAsResult(new ListEntitlementsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEntitlementsResponse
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

<code>[ListEntitlementsRequest](src/AmazonMediaconnect/Requests/Entitlements/ListEntitlementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEntitlementsResponse](src/AmazonMediaconnect/Models/ListEntitlementsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListEntitlementsError](src/AmazonMediaconnect/Errors/ListEntitlementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEntitlementsResponse, ListEntitlementsError&gt;&gt; ListEntitlementsAsResult(ListEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RevokeFlowEntitlementResponse&gt; RevokeFlowEntitlement(RevokeFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes an entitlement from a flow. Once an entitlement is revoked, the content becomes unavailable to the subscriber and the associated output is removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Entitlements.RevokeFlowEntitlement(new RevokeFlowEntitlementRequest
    {
        EntitlementArn = "some example string",
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type RevokeFlowEntitlementResponse
}
catch (ApiException<RevokeFlowEntitlementError> ex)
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
var result = await client.Entitlements.RevokeFlowEntitlementAsResult(new RevokeFlowEntitlementRequest
{
    EntitlementArn = "some example string",
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RevokeFlowEntitlementResponse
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

<code>[RevokeFlowEntitlementRequest](src/AmazonMediaconnect/Requests/Entitlements/RevokeFlowEntitlementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RevokeFlowEntitlementResponse](src/AmazonMediaconnect/Models/RevokeFlowEntitlementResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RevokeFlowEntitlementError](src/AmazonMediaconnect/Errors/RevokeFlowEntitlementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RevokeFlowEntitlementResponse, RevokeFlowEntitlementError&gt;&gt; RevokeFlowEntitlementAsResult(RevokeFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowEntitlementResponse&gt; UpdateFlowEntitlement(UpdateFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an entitlement. You can change an entitlement's description, subscribers, and encryption. If you change the subscribers, the service will remove the outputs that are are used by the subscribers that are removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Entitlements.UpdateFlowEntitlement(new UpdateFlowEntitlementRequest
    {
        EntitlementArn = "some example string",
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowEntitlementResponse
}
catch (ApiException<UpdateFlowEntitlementError> ex)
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
var result = await client.Entitlements.UpdateFlowEntitlementAsResult(new UpdateFlowEntitlementRequest
{
    EntitlementArn = "some example string",
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowEntitlementResponse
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

<code>[UpdateFlowEntitlementRequest](src/AmazonMediaconnect/Requests/Entitlements/UpdateFlowEntitlementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowEntitlementResponse](src/AmazonMediaconnect/Models/UpdateFlowEntitlementResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowEntitlementError](src/AmazonMediaconnect/Errors/UpdateFlowEntitlementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowEntitlementResponse, UpdateFlowEntitlementError&gt;&gt; UpdateFlowEntitlementAsResult(UpdateFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Flows

> Source: [Flows](src/AmazonMediaconnect/Api/Flows.cs)

<details>
<summary><code>Task&lt;AddFlowMediaStreamsResponse&gt; AddFlowMediaStreams(AddFlowMediaStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds media streams to an existing flow. After you add a media stream to a flow, you can associate it with a source and/or an output that uses the ST 2110 JPEG XS or CDI protocol.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.AddFlowMediaStreams(new AddFlowMediaStreamsRequest
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type AddFlowMediaStreamsResponse
}
catch (ApiException<AddFlowMediaStreamsError> ex)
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
var result = await client.Flows.AddFlowMediaStreamsAsResult(new AddFlowMediaStreamsRequest
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowMediaStreamsResponse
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

<code>[AddFlowMediaStreamsRequest](src/AmazonMediaconnect/Requests/Flows/AddFlowMediaStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowMediaStreamsResponse](src/AmazonMediaconnect/Models/AddFlowMediaStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowMediaStreamsError](src/AmazonMediaconnect/Errors/AddFlowMediaStreamsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowMediaStreamsResponse, AddFlowMediaStreamsError&gt;&gt; AddFlowMediaStreamsAsResult(AddFlowMediaStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddFlowOutputsResponse&gt; AddFlowOutputs(AddFlowOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds outputs to an existing flow. You can create up to 50 outputs per flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.AddFlowOutputs(new AddFlowOutputsRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type AddFlowOutputsResponse
}
catch (ApiException<AddFlowOutputsError> ex)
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
var result = await client.Flows.AddFlowOutputsAsResult(new AddFlowOutputsRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowOutputsResponse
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

<code>[AddFlowOutputsRequest](src/AmazonMediaconnect/Requests/Flows/AddFlowOutputsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowOutputsResponse](src/AmazonMediaconnect/Models/AddFlowOutputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowOutputsError](src/AmazonMediaconnect/Errors/AddFlowOutputsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowOutputsResponse, AddFlowOutputsError&gt;&gt; AddFlowOutputsAsResult(AddFlowOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddFlowSourcesResponse&gt; AddFlowSources(AddFlowSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds sources to a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.AddFlowSources(new AddFlowSourcesRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type AddFlowSourcesResponse
}
catch (ApiException<AddFlowSourcesError> ex)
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
var result = await client.Flows.AddFlowSourcesAsResult(new AddFlowSourcesRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowSourcesResponse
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

<code>[AddFlowSourcesRequest](src/AmazonMediaconnect/Requests/Flows/AddFlowSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowSourcesResponse](src/AmazonMediaconnect/Models/AddFlowSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowSourcesError](src/AmazonMediaconnect/Errors/AddFlowSourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowSourcesResponse, AddFlowSourcesError&gt;&gt; AddFlowSourcesAsResult(AddFlowSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddFlowVpcInterfacesResponse&gt; AddFlowVpcInterfaces(AddFlowVpcInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds VPC interfaces to a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.AddFlowVpcInterfaces(new AddFlowVpcInterfacesRequest
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type AddFlowVpcInterfacesResponse
}
catch (ApiException<AddFlowVpcInterfacesError> ex)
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
var result = await client.Flows.AddFlowVpcInterfacesAsResult(new AddFlowVpcInterfacesRequest
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowVpcInterfacesResponse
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

<code>[AddFlowVpcInterfacesRequest](src/AmazonMediaconnect/Requests/Flows/AddFlowVpcInterfacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowVpcInterfacesResponse](src/AmazonMediaconnect/Models/AddFlowVpcInterfacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowVpcInterfacesError](src/AmazonMediaconnect/Errors/AddFlowVpcInterfacesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowVpcInterfacesResponse, AddFlowVpcInterfacesError&gt;&gt; AddFlowVpcInterfacesAsResult(AddFlowVpcInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFlowResponse&gt; CreateFlow(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new flow. The request must include one source. The request optionally can include outputs (up to 50) and entitlements (up to 50).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.CreateFlow(new CreateFlowRequest());
    // TODO: Handle 'response' of type CreateFlowResponse
}
catch (ApiException<CreateFlowError> ex)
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
var result = await client.Flows.CreateFlowAsResult(new CreateFlowRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFlowResponse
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

<code>[CreateFlowRequest](src/AmazonMediaconnect/Requests/Flows/CreateFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFlowResponse](src/AmazonMediaconnect/Models/CreateFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[CreateFlowError](src/AmazonMediaconnect/Errors/CreateFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFlowResponse, CreateFlowError&gt;&gt; CreateFlowAsResult(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteFlowResponse&gt; DeleteFlow(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a flow. Before you can delete a flow, you must stop the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.DeleteFlow(new DeleteFlowRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type DeleteFlowResponse
}
catch (ApiException<DeleteFlowError> ex)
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
var result = await client.Flows.DeleteFlowAsResult(new DeleteFlowRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteFlowResponse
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

<code>[DeleteFlowRequest](src/AmazonMediaconnect/Requests/Flows/DeleteFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteFlowResponse](src/AmazonMediaconnect/Models/DeleteFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeleteFlowError](src/AmazonMediaconnect/Errors/DeleteFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteFlowResponse, DeleteFlowError&gt;&gt; DeleteFlowAsResult(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFlowResponse&gt; DescribeFlow(DescribeFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of a flow. The response includes the flow Amazon Resource Name (ARN), name, and Availability Zone, as well as details about the source, outputs, and entitlements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.DescribeFlow(new DescribeFlowRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type DescribeFlowResponse
}
catch (ApiException<DescribeFlowError> ex)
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
var result = await client.Flows.DescribeFlowAsResult(new DescribeFlowRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFlowResponse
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

<code>[DescribeFlowRequest](src/AmazonMediaconnect/Requests/Flows/DescribeFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFlowResponse](src/AmazonMediaconnect/Models/DescribeFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeFlowError](src/AmazonMediaconnect/Errors/DescribeFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFlowResponse, DescribeFlowError&gt;&gt; DescribeFlowAsResult(DescribeFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GrantFlowEntitlementsResponse&gt; GrantFlowEntitlements2(GrantFlowEntitlements2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Grants entitlements to an existing flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.GrantFlowEntitlements2(new GrantFlowEntitlements2Request
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type GrantFlowEntitlementsResponse
}
catch (ApiException<GrantFlowEntitlements2Error> ex)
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
var result = await client.Flows.GrantFlowEntitlements2AsResult(new GrantFlowEntitlements2Request
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GrantFlowEntitlementsResponse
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

<code>[GrantFlowEntitlements2Request](src/AmazonMediaconnect/Requests/Flows/GrantFlowEntitlements2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GrantFlowEntitlementsResponse](src/AmazonMediaconnect/Models/GrantFlowEntitlementsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GrantFlowEntitlements2Error](src/AmazonMediaconnect/Errors/GrantFlowEntitlements2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GrantFlowEntitlementsResponse, GrantFlowEntitlements2Error&gt;&gt; GrantFlowEntitlements2AsResult(GrantFlowEntitlements2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowsResponse&gt; ListFlows(ListFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of flows that are associated with this account. This request returns a paginated result.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.ListFlows(new ListFlowsRequest());
    // TODO: Handle 'response' of type ListFlowsResponse
}
catch (ApiException<ListFlowsError> ex)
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
var result = await client.Flows.ListFlowsAsResult(new ListFlowsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFlowsResponse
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

<code>[ListFlowsRequest](src/AmazonMediaconnect/Requests/Flows/ListFlowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowsResponse](src/AmazonMediaconnect/Models/ListFlowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListFlowsError](src/AmazonMediaconnect/Errors/ListFlowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFlowsResponse, ListFlowsError&gt;&gt; ListFlowsAsResult(ListFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowMediaStreamResponse&gt; RemoveFlowMediaStream(RemoveFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a media stream from a flow. This action is only available if the media stream is not associated with a source or output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.RemoveFlowMediaStream(new RemoveFlowMediaStreamRequest
    {
        FlowArn = "some example string",
        MediaStreamName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowMediaStreamResponse
}
catch (ApiException<RemoveFlowMediaStreamError> ex)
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
var result = await client.Flows.RemoveFlowMediaStreamAsResult(new RemoveFlowMediaStreamRequest
{
    FlowArn = "some example string",
    MediaStreamName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowMediaStreamResponse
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

<code>[RemoveFlowMediaStreamRequest](src/AmazonMediaconnect/Requests/Flows/RemoveFlowMediaStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowMediaStreamResponse](src/AmazonMediaconnect/Models/RemoveFlowMediaStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowMediaStreamError](src/AmazonMediaconnect/Errors/RemoveFlowMediaStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowMediaStreamResponse, RemoveFlowMediaStreamError&gt;&gt; RemoveFlowMediaStreamAsResult(RemoveFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowOutputResponse&gt; RemoveFlowOutput(RemoveFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an output from an existing flow. This request can be made only on an output that does not have an entitlement associated with it. If the output has an entitlement, you must revoke the entitlement instead. When an entitlement is revoked from a flow, the service automatically removes the associated output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.RemoveFlowOutput(new RemoveFlowOutputRequest
    {
        FlowArn = "some example string",
        OutputArn = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowOutputResponse
}
catch (ApiException<RemoveFlowOutputError> ex)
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
var result = await client.Flows.RemoveFlowOutputAsResult(new RemoveFlowOutputRequest
{
    FlowArn = "some example string",
    OutputArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowOutputResponse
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

<code>[RemoveFlowOutputRequest](src/AmazonMediaconnect/Requests/Flows/RemoveFlowOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowOutputResponse](src/AmazonMediaconnect/Models/RemoveFlowOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowOutputError](src/AmazonMediaconnect/Errors/RemoveFlowOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowOutputResponse, RemoveFlowOutputError&gt;&gt; RemoveFlowOutputAsResult(RemoveFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowSourceResponse&gt; RemoveFlowSource(RemoveFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.RemoveFlowSource(new RemoveFlowSourceRequest
    {
        FlowArn = "some example string",
        SourceArn = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowSourceResponse
}
catch (ApiException<RemoveFlowSourceError> ex)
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
var result = await client.Flows.RemoveFlowSourceAsResult(new RemoveFlowSourceRequest
{
    FlowArn = "some example string",
    SourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowSourceResponse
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

<code>[RemoveFlowSourceRequest](src/AmazonMediaconnect/Requests/Flows/RemoveFlowSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowSourceResponse](src/AmazonMediaconnect/Models/RemoveFlowSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowSourceError](src/AmazonMediaconnect/Errors/RemoveFlowSourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowSourceResponse, RemoveFlowSourceError&gt;&gt; RemoveFlowSourceAsResult(RemoveFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowVpcInterfaceResponse&gt; RemoveFlowVpcInterface(RemoveFlowVpcInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a VPC Interface from an existing flow. This request can be made only on a VPC interface that does not have a Source or Output associated with it. If the VPC interface is referenced by a Source or Output, you must first delete or update the Source or Output to no longer reference the VPC interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.RemoveFlowVpcInterface(new RemoveFlowVpcInterfaceRequest
    {
        FlowArn = "some example string",
        VpcInterfaceName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowVpcInterfaceResponse
}
catch (ApiException<RemoveFlowVpcInterfaceError> ex)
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
var result = await client.Flows.RemoveFlowVpcInterfaceAsResult(new RemoveFlowVpcInterfaceRequest
{
    FlowArn = "some example string",
    VpcInterfaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowVpcInterfaceResponse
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

<code>[RemoveFlowVpcInterfaceRequest](src/AmazonMediaconnect/Requests/Flows/RemoveFlowVpcInterfaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowVpcInterfaceResponse](src/AmazonMediaconnect/Models/RemoveFlowVpcInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowVpcInterfaceError](src/AmazonMediaconnect/Errors/RemoveFlowVpcInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowVpcInterfaceResponse, RemoveFlowVpcInterfaceError&gt;&gt; RemoveFlowVpcInterfaceAsResult(RemoveFlowVpcInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RevokeFlowEntitlementResponse&gt; RevokeFlowEntitlement2(RevokeFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes an entitlement from a flow. Once an entitlement is revoked, the content becomes unavailable to the subscriber and the associated output is removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.RevokeFlowEntitlement2(new RevokeFlowEntitlement2Request
    {
        EntitlementArn = "some example string",
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type RevokeFlowEntitlementResponse
}
catch (ApiException<RevokeFlowEntitlement2Error> ex)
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
var result = await client.Flows.RevokeFlowEntitlement2AsResult(new RevokeFlowEntitlement2Request
{
    EntitlementArn = "some example string",
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RevokeFlowEntitlementResponse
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

<code>[RevokeFlowEntitlement2Request](src/AmazonMediaconnect/Requests/Flows/RevokeFlowEntitlement2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RevokeFlowEntitlementResponse](src/AmazonMediaconnect/Models/RevokeFlowEntitlementResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RevokeFlowEntitlement2Error](src/AmazonMediaconnect/Errors/RevokeFlowEntitlement2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RevokeFlowEntitlementResponse, RevokeFlowEntitlement2Error&gt;&gt; RevokeFlowEntitlement2AsResult(RevokeFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartFlowResponse&gt; StartFlow(StartFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.StartFlow(new StartFlowRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type StartFlowResponse
}
catch (ApiException<StartFlowError> ex)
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
var result = await client.Flows.StartFlowAsResult(new StartFlowRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartFlowResponse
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

<code>[StartFlowRequest](src/AmazonMediaconnect/Requests/Flows/StartFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartFlowResponse](src/AmazonMediaconnect/Models/StartFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[StartFlowError](src/AmazonMediaconnect/Errors/StartFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartFlowResponse, StartFlowError&gt;&gt; StartFlowAsResult(StartFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopFlowResponse&gt; StopFlow(StopFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.StopFlow(new StopFlowRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type StopFlowResponse
}
catch (ApiException<StopFlowError> ex)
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
var result = await client.Flows.StopFlowAsResult(new StopFlowRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopFlowResponse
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

<code>[StopFlowRequest](src/AmazonMediaconnect/Requests/Flows/StopFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopFlowResponse](src/AmazonMediaconnect/Models/StopFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[StopFlowError](src/AmazonMediaconnect/Errors/StopFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopFlowResponse, StopFlowError&gt;&gt; StopFlowAsResult(StopFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowResponse&gt; UpdateFlow(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlow(new UpdateFlowRequest { FlowArn = "some example string" });
    // TODO: Handle 'response' of type UpdateFlowResponse
}
catch (ApiException<UpdateFlowError> ex)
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
var result = await client.Flows.UpdateFlowAsResult(new UpdateFlowRequest { FlowArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowResponse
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

<code>[UpdateFlowRequest](src/AmazonMediaconnect/Requests/Flows/UpdateFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowResponse](src/AmazonMediaconnect/Models/UpdateFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowError](src/AmazonMediaconnect/Errors/UpdateFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowResponse, UpdateFlowError&gt;&gt; UpdateFlowAsResult(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowEntitlementResponse&gt; UpdateFlowEntitlement2(UpdateFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an entitlement. You can change an entitlement's description, subscribers, and encryption. If you change the subscribers, the service will remove the outputs that are are used by the subscribers that are removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlowEntitlement2(new UpdateFlowEntitlement2Request
    {
        EntitlementArn = "some example string",
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowEntitlementResponse
}
catch (ApiException<UpdateFlowEntitlement2Error> ex)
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
var result = await client.Flows.UpdateFlowEntitlement2AsResult(new UpdateFlowEntitlement2Request
{
    EntitlementArn = "some example string",
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowEntitlementResponse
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

<code>[UpdateFlowEntitlement2Request](src/AmazonMediaconnect/Requests/Flows/UpdateFlowEntitlement2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowEntitlementResponse](src/AmazonMediaconnect/Models/UpdateFlowEntitlementResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowEntitlement2Error](src/AmazonMediaconnect/Errors/UpdateFlowEntitlement2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowEntitlementResponse, UpdateFlowEntitlement2Error&gt;&gt; UpdateFlowEntitlement2AsResult(UpdateFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowMediaStreamResponse&gt; UpdateFlowMediaStream(UpdateFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing media stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlowMediaStream(new UpdateFlowMediaStreamRequest
    {
        FlowArn = "some example string",
        MediaStreamName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowMediaStreamResponse
}
catch (ApiException<UpdateFlowMediaStreamError> ex)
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
var result = await client.Flows.UpdateFlowMediaStreamAsResult(new UpdateFlowMediaStreamRequest
{
    FlowArn = "some example string",
    MediaStreamName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowMediaStreamResponse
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

<code>[UpdateFlowMediaStreamRequest](src/AmazonMediaconnect/Requests/Flows/UpdateFlowMediaStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowMediaStreamResponse](src/AmazonMediaconnect/Models/UpdateFlowMediaStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowMediaStreamError](src/AmazonMediaconnect/Errors/UpdateFlowMediaStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowMediaStreamResponse, UpdateFlowMediaStreamError&gt;&gt; UpdateFlowMediaStreamAsResult(UpdateFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowOutputResponse&gt; UpdateFlowOutput(UpdateFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing flow output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlowOutput(new UpdateFlowOutputRequest
    {
        FlowArn = "some example string",
        OutputArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowOutputResponse
}
catch (ApiException<UpdateFlowOutputError> ex)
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
var result = await client.Flows.UpdateFlowOutputAsResult(new UpdateFlowOutputRequest
{
    FlowArn = "some example string",
    OutputArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowOutputResponse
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

<code>[UpdateFlowOutputRequest](src/AmazonMediaconnect/Requests/Flows/UpdateFlowOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowOutputResponse](src/AmazonMediaconnect/Models/UpdateFlowOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowOutputError](src/AmazonMediaconnect/Errors/UpdateFlowOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowOutputResponse, UpdateFlowOutputError&gt;&gt; UpdateFlowOutputAsResult(UpdateFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowSourceResponse&gt; UpdateFlowSource(UpdateFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlowSource(new UpdateFlowSourceRequest
    {
        FlowArn = "some example string",
        SourceArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowSourceResponse
}
catch (ApiException<UpdateFlowSourceError> ex)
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
var result = await client.Flows.UpdateFlowSourceAsResult(new UpdateFlowSourceRequest
{
    FlowArn = "some example string",
    SourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowSourceResponse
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

<code>[UpdateFlowSourceRequest](src/AmazonMediaconnect/Requests/Flows/UpdateFlowSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowSourceResponse](src/AmazonMediaconnect/Models/UpdateFlowSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowSourceError](src/AmazonMediaconnect/Errors/UpdateFlowSourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowSourceResponse, UpdateFlowSourceError&gt;&gt; UpdateFlowSourceAsResult(UpdateFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GatewayInstances

> Source: [GatewayInstances](src/AmazonMediaconnect/Api/GatewayInstances.cs)

<details>
<summary><code>Task&lt;DeregisterGatewayInstanceResponse&gt; DeregisterGatewayInstance(DeregisterGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters an instance. Before you deregister an instance, all bridges running on the instance must be stopped. If you want to deregister an instance without stopping the bridges, you must use the --force option.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GatewayInstances.DeregisterGatewayInstance(new DeregisterGatewayInstanceRequest
    {
        GatewayInstanceArn = "some example string",
    });
    // TODO: Handle 'response' of type DeregisterGatewayInstanceResponse
}
catch (ApiException<DeregisterGatewayInstanceError> ex)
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
var result = await client.GatewayInstances.DeregisterGatewayInstanceAsResult(new DeregisterGatewayInstanceRequest
{
    GatewayInstanceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeregisterGatewayInstanceResponse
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

<code>[DeregisterGatewayInstanceRequest](src/AmazonMediaconnect/Requests/GatewayInstances/DeregisterGatewayInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeregisterGatewayInstanceResponse](src/AmazonMediaconnect/Models/DeregisterGatewayInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeregisterGatewayInstanceError](src/AmazonMediaconnect/Errors/DeregisterGatewayInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeregisterGatewayInstanceResponse, DeregisterGatewayInstanceError&gt;&gt; DeregisterGatewayInstanceAsResult(DeregisterGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGatewayInstanceResponse&gt; DescribeGatewayInstance(DescribeGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of an instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GatewayInstances.DescribeGatewayInstance(new DescribeGatewayInstanceRequest
    {
        GatewayInstanceArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeGatewayInstanceResponse
}
catch (ApiException<DescribeGatewayInstanceError> ex)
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
var result = await client.GatewayInstances.DescribeGatewayInstanceAsResult(new DescribeGatewayInstanceRequest
{
    GatewayInstanceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeGatewayInstanceResponse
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

<code>[DescribeGatewayInstanceRequest](src/AmazonMediaconnect/Requests/GatewayInstances/DescribeGatewayInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGatewayInstanceResponse](src/AmazonMediaconnect/Models/DescribeGatewayInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayInstanceError](src/AmazonMediaconnect/Errors/DescribeGatewayInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeGatewayInstanceResponse, DescribeGatewayInstanceError&gt;&gt; DescribeGatewayInstanceAsResult(DescribeGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewayInstancesResponse&gt; ListGatewayInstances(ListGatewayInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of instances associated with the Amazon Web Services account. This request returns a paginated result. You can use the filterArn property to display only the instances associated with the selected Gateway Amazon Resource Name (ARN).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GatewayInstances.ListGatewayInstances(new ListGatewayInstancesRequest());
    // TODO: Handle 'response' of type ListGatewayInstancesResponse
}
catch (ApiException<ListGatewayInstancesError> ex)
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
var result = await client.GatewayInstances.ListGatewayInstancesAsResult(new ListGatewayInstancesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGatewayInstancesResponse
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

<code>[ListGatewayInstancesRequest](src/AmazonMediaconnect/Requests/GatewayInstances/ListGatewayInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewayInstancesResponse](src/AmazonMediaconnect/Models/ListGatewayInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListGatewayInstancesError](src/AmazonMediaconnect/Errors/ListGatewayInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGatewayInstancesResponse, ListGatewayInstancesError&gt;&gt; ListGatewayInstancesAsResult(ListGatewayInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGatewayInstanceResponse&gt; UpdateGatewayInstance(UpdateGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing gateway instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GatewayInstances.UpdateGatewayInstance(new UpdateGatewayInstanceRequest
    {
        GatewayInstanceArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGatewayInstanceResponse
}
catch (ApiException<UpdateGatewayInstanceError> ex)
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
var result = await client.GatewayInstances.UpdateGatewayInstanceAsResult(new UpdateGatewayInstanceRequest
{
    GatewayInstanceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateGatewayInstanceResponse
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

<code>[UpdateGatewayInstanceRequest](src/AmazonMediaconnect/Requests/GatewayInstances/UpdateGatewayInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGatewayInstanceResponse](src/AmazonMediaconnect/Models/UpdateGatewayInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayInstanceError](src/AmazonMediaconnect/Errors/UpdateGatewayInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateGatewayInstanceResponse, UpdateGatewayInstanceError&gt;&gt; UpdateGatewayInstanceAsResult(UpdateGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Gateways

> Source: [Gateways](src/AmazonMediaconnect/Api/Gateways.cs)

<details>
<summary><code>Task&lt;CreateGatewayResponse&gt; CreateGateway(CreateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new gateway. The request must include at least one network (up to four).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.CreateGateway(new CreateGatewayRequest());
    // TODO: Handle 'response' of type CreateGatewayResponse
}
catch (ApiException<CreateGatewayError> ex)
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
var result = await client.Gateways.CreateGatewayAsResult(new CreateGatewayRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGatewayResponse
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

<code>[CreateGatewayRequest](src/AmazonMediaconnect/Requests/Gateways/CreateGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGatewayResponse](src/AmazonMediaconnect/Models/CreateGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayError](src/AmazonMediaconnect/Errors/CreateGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGatewayResponse, CreateGatewayError&gt;&gt; CreateGatewayAsResult(CreateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGatewayResponse&gt; DeleteGateway(DeleteGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway. Before you can delete a gateway, you must deregister its instances and delete its bridges.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.DeleteGateway(new DeleteGatewayRequest { GatewayArn = "some example string" });
    // TODO: Handle 'response' of type DeleteGatewayResponse
}
catch (ApiException<DeleteGatewayError> ex)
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
var result = await client.Gateways.DeleteGatewayAsResult(new DeleteGatewayRequest
{
    GatewayArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteGatewayResponse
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

<code>[DeleteGatewayRequest](src/AmazonMediaconnect/Requests/Gateways/DeleteGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGatewayResponse](src/AmazonMediaconnect/Models/DeleteGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayError](src/AmazonMediaconnect/Errors/DeleteGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteGatewayResponse, DeleteGatewayError&gt;&gt; DeleteGatewayAsResult(DeleteGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGatewayResponse&gt; DescribeGateway(DescribeGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of a gateway. The response includes the gateway Amazon Resource Name (ARN), name, and CIDR blocks, as well as details about the networks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.DescribeGateway(new DescribeGatewayRequest
    {
        GatewayArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeGatewayResponse
}
catch (ApiException<DescribeGatewayError> ex)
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
var result = await client.Gateways.DescribeGatewayAsResult(new DescribeGatewayRequest
{
    GatewayArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeGatewayResponse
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

<code>[DescribeGatewayRequest](src/AmazonMediaconnect/Requests/Gateways/DescribeGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGatewayResponse](src/AmazonMediaconnect/Models/DescribeGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayError](src/AmazonMediaconnect/Errors/DescribeGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeGatewayResponse, DescribeGatewayError&gt;&gt; DescribeGatewayAsResult(DescribeGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewaysResponse&gt; ListGateways(ListGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of gateways that are associated with this account. This request returns a paginated result.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.ListGateways(new ListGatewaysRequest());
    // TODO: Handle 'response' of type ListGatewaysResponse
}
catch (ApiException<ListGatewaysError> ex)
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
var result = await client.Gateways.ListGatewaysAsResult(new ListGatewaysRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGatewaysResponse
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

<code>[ListGatewaysRequest](src/AmazonMediaconnect/Requests/Gateways/ListGatewaysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewaysResponse](src/AmazonMediaconnect/Models/ListGatewaysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListGatewaysError](src/AmazonMediaconnect/Errors/ListGatewaysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGatewaysResponse, ListGatewaysError&gt;&gt; ListGatewaysAsResult(ListGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mediastreams

> Source: [Mediastreams](src/AmazonMediaconnect/Api/Mediastreams.cs)

<details>
<summary><code>Task&lt;AddFlowMediaStreamsResponse&gt; AddFlowMediaStreams2(AddFlowMediaStreams2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds media streams to an existing flow. After you add a media stream to a flow, you can associate it with a source and/or an output that uses the ST 2110 JPEG XS or CDI protocol.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mediastreams.AddFlowMediaStreams2(new AddFlowMediaStreams2Request
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type AddFlowMediaStreamsResponse
}
catch (ApiException<AddFlowMediaStreams2Error> ex)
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
var result = await client.Mediastreams.AddFlowMediaStreams2AsResult(new AddFlowMediaStreams2Request
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowMediaStreamsResponse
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

<code>[AddFlowMediaStreams2Request](src/AmazonMediaconnect/Requests/Mediastreams/AddFlowMediaStreams2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowMediaStreamsResponse](src/AmazonMediaconnect/Models/AddFlowMediaStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowMediaStreams2Error](src/AmazonMediaconnect/Errors/AddFlowMediaStreams2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowMediaStreamsResponse, AddFlowMediaStreams2Error&gt;&gt; AddFlowMediaStreams2AsResult(AddFlowMediaStreams2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowMediaStreamResponse&gt; RemoveFlowMediaStream2(RemoveFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a media stream from a flow. This action is only available if the media stream is not associated with a source or output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mediastreams.RemoveFlowMediaStream2(new RemoveFlowMediaStream2Request
    {
        FlowArn = "some example string",
        MediaStreamName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowMediaStreamResponse
}
catch (ApiException<RemoveFlowMediaStream2Error> ex)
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
var result = await client.Mediastreams.RemoveFlowMediaStream2AsResult(new RemoveFlowMediaStream2Request
{
    FlowArn = "some example string",
    MediaStreamName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowMediaStreamResponse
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

<code>[RemoveFlowMediaStream2Request](src/AmazonMediaconnect/Requests/Mediastreams/RemoveFlowMediaStream2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowMediaStreamResponse](src/AmazonMediaconnect/Models/RemoveFlowMediaStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowMediaStream2Error](src/AmazonMediaconnect/Errors/RemoveFlowMediaStream2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowMediaStreamResponse, RemoveFlowMediaStream2Error&gt;&gt; RemoveFlowMediaStream2AsResult(RemoveFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowMediaStreamResponse&gt; UpdateFlowMediaStream2(UpdateFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing media stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mediastreams.UpdateFlowMediaStream2(new UpdateFlowMediaStream2Request
    {
        FlowArn = "some example string",
        MediaStreamName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowMediaStreamResponse
}
catch (ApiException<UpdateFlowMediaStream2Error> ex)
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
var result = await client.Mediastreams.UpdateFlowMediaStream2AsResult(new UpdateFlowMediaStream2Request
{
    FlowArn = "some example string",
    MediaStreamName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowMediaStreamResponse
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

<code>[UpdateFlowMediaStream2Request](src/AmazonMediaconnect/Requests/Mediastreams/UpdateFlowMediaStream2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowMediaStreamResponse](src/AmazonMediaconnect/Models/UpdateFlowMediaStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowMediaStream2Error](src/AmazonMediaconnect/Errors/UpdateFlowMediaStream2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowMediaStreamResponse, UpdateFlowMediaStream2Error&gt;&gt; UpdateFlowMediaStream2AsResult(UpdateFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Offerings

> Source: [Offerings](src/AmazonMediaconnect/Api/Offerings.cs)

<details>
<summary><code>Task&lt;DescribeOfferingResponse&gt; DescribeOffering(DescribeOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of an offering. The response includes the offering description, duration, outbound bandwidth, price, and Amazon Resource Name (ARN).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Offerings.DescribeOffering(new DescribeOfferingRequest
    {
        OfferingArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeOfferingResponse
}
catch (ApiException<DescribeOfferingError> ex)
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
var result = await client.Offerings.DescribeOfferingAsResult(new DescribeOfferingRequest
{
    OfferingArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeOfferingResponse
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

<code>[DescribeOfferingRequest](src/AmazonMediaconnect/Requests/Offerings/DescribeOfferingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOfferingResponse](src/AmazonMediaconnect/Models/DescribeOfferingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeOfferingError](src/AmazonMediaconnect/Errors/DescribeOfferingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeOfferingResponse, DescribeOfferingError&gt;&gt; DescribeOfferingAsResult(DescribeOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOfferingsResponse&gt; ListOfferings(ListOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of all offerings that are available to this account in the current Amazon Web Services Region. If you have an active reservation (which means you've purchased an offering that has already started and hasn't expired yet), your account isn't eligible for other offerings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Offerings.ListOfferings(new ListOfferingsRequest());
    // TODO: Handle 'response' of type ListOfferingsResponse
}
catch (ApiException<ListOfferingsError> ex)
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
var result = await client.Offerings.ListOfferingsAsResult(new ListOfferingsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListOfferingsResponse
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

<code>[ListOfferingsRequest](src/AmazonMediaconnect/Requests/Offerings/ListOfferingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOfferingsResponse](src/AmazonMediaconnect/Models/ListOfferingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListOfferingsError](src/AmazonMediaconnect/Errors/ListOfferingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListOfferingsResponse, ListOfferingsError&gt;&gt; ListOfferingsAsResult(ListOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseOfferingResponse&gt; PurchaseOffering(PurchaseOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a request to purchase an offering. If you already have an active reservation, you can't purchase another offering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Offerings.PurchaseOffering(new PurchaseOfferingRequest
    {
        OfferingArn = "some example string",
    });
    // TODO: Handle 'response' of type PurchaseOfferingResponse
}
catch (ApiException<PurchaseOfferingError> ex)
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
var result = await client.Offerings.PurchaseOfferingAsResult(new PurchaseOfferingRequest
{
    OfferingArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PurchaseOfferingResponse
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

<code>[PurchaseOfferingRequest](src/AmazonMediaconnect/Requests/Offerings/PurchaseOfferingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseOfferingResponse](src/AmazonMediaconnect/Models/PurchaseOfferingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[PurchaseOfferingError](src/AmazonMediaconnect/Errors/PurchaseOfferingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PurchaseOfferingResponse, PurchaseOfferingError&gt;&gt; PurchaseOfferingAsResult(PurchaseOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonMediaconnect/Api/Operations.cs)

<details>
<summary><code>Task&lt;AddFlowVpcInterfacesResponse&gt; AddFlowVpcInterfaces2(AddFlowVpcInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds VPC interfaces to a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AddFlowVpcInterfaces2(new AddFlowVpcInterfaces2Request
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type AddFlowVpcInterfacesResponse
}
catch (ApiException<AddFlowVpcInterfaces2Error> ex)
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
var result = await client.Operations.AddFlowVpcInterfaces2AsResult(new AddFlowVpcInterfaces2Request
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowVpcInterfacesResponse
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

<code>[AddFlowVpcInterfaces2Request](src/AmazonMediaconnect/Requests/Operations/AddFlowVpcInterfaces2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowVpcInterfacesResponse](src/AmazonMediaconnect/Models/AddFlowVpcInterfacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowVpcInterfaces2Error](src/AmazonMediaconnect/Errors/AddFlowVpcInterfaces2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowVpcInterfacesResponse, AddFlowVpcInterfaces2Error&gt;&gt; AddFlowVpcInterfaces2AsResult(AddFlowVpcInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetRouterInputResponse&gt; BatchGetRouterInput(BatchGetRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple router inputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetRouterInput(new BatchGetRouterInputRequest
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetRouterInputResponse
}
catch (ApiException<BatchGetRouterInputApiError> ex)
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
var result = await client.Operations.BatchGetRouterInputAsResult(new BatchGetRouterInputRequest
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRouterInputResponse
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

<code>[BatchGetRouterInputRequest](src/AmazonMediaconnect/Requests/Operations/BatchGetRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRouterInputResponse](src/AmazonMediaconnect/Models/BatchGetRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetRouterInputApiError](src/AmazonMediaconnect/Errors/BatchGetRouterInputApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRouterInputResponse, BatchGetRouterInputApiError&gt;&gt; BatchGetRouterInputAsResult(BatchGetRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetRouterNetworkInterfaceResponse&gt; BatchGetRouterNetworkInterface(BatchGetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple router network interfaces in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetRouterNetworkInterface(new BatchGetRouterNetworkInterfaceRequest
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetRouterNetworkInterfaceResponse
}
catch (ApiException<BatchGetRouterNetworkInterfaceApiError> ex)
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
var result = await client.Operations.BatchGetRouterNetworkInterfaceAsResult(new BatchGetRouterNetworkInterfaceRequest
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRouterNetworkInterfaceResponse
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

<code>[BatchGetRouterNetworkInterfaceRequest](src/AmazonMediaconnect/Requests/Operations/BatchGetRouterNetworkInterfaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRouterNetworkInterfaceResponse](src/AmazonMediaconnect/Models/BatchGetRouterNetworkInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetRouterNetworkInterfaceApiError](src/AmazonMediaconnect/Errors/BatchGetRouterNetworkInterfaceApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRouterNetworkInterfaceResponse, BatchGetRouterNetworkInterfaceApiError&gt;&gt; BatchGetRouterNetworkInterfaceAsResult(BatchGetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetRouterOutputResponse&gt; BatchGetRouterOutput(BatchGetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple router outputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetRouterOutput(new BatchGetRouterOutputRequest
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetRouterOutputResponse
}
catch (ApiException<BatchGetRouterOutputApiError> ex)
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
var result = await client.Operations.BatchGetRouterOutputAsResult(new BatchGetRouterOutputRequest
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRouterOutputResponse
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

<code>[BatchGetRouterOutputRequest](src/AmazonMediaconnect/Requests/Operations/BatchGetRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRouterOutputResponse](src/AmazonMediaconnect/Models/BatchGetRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetRouterOutputApiError](src/AmazonMediaconnect/Errors/BatchGetRouterOutputApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRouterOutputResponse, BatchGetRouterOutputApiError&gt;&gt; BatchGetRouterOutputAsResult(BatchGetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetSourceEndpointResponse&gt; BatchGetSourceEndpoint(BatchGetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple source endpoints in a single request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetSourceEndpoint(new BatchGetSourceEndpointRequest
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetSourceEndpointResponse
}
catch (ApiException<BatchGetSourceEndpointApiError> ex)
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
var result = await client.Operations.BatchGetSourceEndpointAsResult(new BatchGetSourceEndpointRequest
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetSourceEndpointResponse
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

<code>[BatchGetSourceEndpointRequest](src/AmazonMediaconnect/Requests/Operations/BatchGetSourceEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetSourceEndpointResponse](src/AmazonMediaconnect/Models/BatchGetSourceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetSourceEndpointApiError](src/AmazonMediaconnect/Errors/BatchGetSourceEndpointApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetSourceEndpointResponse, BatchGetSourceEndpointApiError&gt;&gt; BatchGetSourceEndpointAsResult(BatchGetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConnectEndpointsResponse&gt; ConnectEndpoints(ConnectEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Connects a source endpoint to a destination endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ConnectEndpoints(new ConnectEndpointsRequest
    {
        DestinationEndpointArn = "some example string",
    });
    // TODO: Handle 'response' of type ConnectEndpointsResponse
}
catch (ApiException<ConnectEndpointsError> ex)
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
var result = await client.Operations.ConnectEndpointsAsResult(new ConnectEndpointsRequest
{
    DestinationEndpointArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ConnectEndpointsResponse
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

<code>[ConnectEndpointsRequest](src/AmazonMediaconnect/Requests/Operations/ConnectEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConnectEndpointsResponse](src/AmazonMediaconnect/Models/ConnectEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ConnectEndpointsError](src/AmazonMediaconnect/Errors/ConnectEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ConnectEndpointsResponse, ConnectEndpointsError&gt;&gt; ConnectEndpointsAsResult(ConnectEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFlowSourceMetadataResponse&gt; DescribeFlowSourceMetadata(DescribeFlowSourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DescribeFlowSourceMetadata API is used to view information about the flow's source transport stream and programs. This API displays status messages about the flow's source as well as details about the program's video, audio, and other data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeFlowSourceMetadata(new DescribeFlowSourceMetadataRequest
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeFlowSourceMetadataResponse
}
catch (ApiException<DescribeFlowSourceMetadataError> ex)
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
var result = await client.Operations.DescribeFlowSourceMetadataAsResult(new DescribeFlowSourceMetadataRequest
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFlowSourceMetadataResponse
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

<code>[DescribeFlowSourceMetadataRequest](src/AmazonMediaconnect/Requests/Operations/DescribeFlowSourceMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFlowSourceMetadataResponse](src/AmazonMediaconnect/Models/DescribeFlowSourceMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeFlowSourceMetadataError](src/AmazonMediaconnect/Errors/DescribeFlowSourceMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFlowSourceMetadataResponse, DescribeFlowSourceMetadataError&gt;&gt; DescribeFlowSourceMetadataAsResult(DescribeFlowSourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFlowSourceThumbnailResponse&gt; DescribeFlowSourceThumbnail(DescribeFlowSourceThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the thumbnail for the flow source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeFlowSourceThumbnail(new DescribeFlowSourceThumbnailRequest
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeFlowSourceThumbnailResponse
}
catch (ApiException<DescribeFlowSourceThumbnailError> ex)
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
var result = await client.Operations.DescribeFlowSourceThumbnailAsResult(new DescribeFlowSourceThumbnailRequest
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFlowSourceThumbnailResponse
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

<code>[DescribeFlowSourceThumbnailRequest](src/AmazonMediaconnect/Requests/Operations/DescribeFlowSourceThumbnailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFlowSourceThumbnailResponse](src/AmazonMediaconnect/Models/DescribeFlowSourceThumbnailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeFlowSourceThumbnailError](src/AmazonMediaconnect/Errors/DescribeFlowSourceThumbnailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFlowSourceThumbnailResponse, DescribeFlowSourceThumbnailError&gt;&gt; DescribeFlowSourceThumbnailAsResult(DescribeFlowSourceThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisconnectEndpointsResponse&gt; DisconnectEndpoints(DisconnectEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disconnects a source endpoint from a destination endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisconnectEndpoints(new DisconnectEndpointsRequest
    {
        DestinationEndpointArn = "some example string",
    });
    // TODO: Handle 'response' of type DisconnectEndpointsResponse
}
catch (ApiException<DisconnectEndpointsError> ex)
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
var result = await client.Operations.DisconnectEndpointsAsResult(new DisconnectEndpointsRequest
{
    DestinationEndpointArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisconnectEndpointsResponse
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

<code>[DisconnectEndpointsRequest](src/AmazonMediaconnect/Requests/Operations/DisconnectEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisconnectEndpointsResponse](src/AmazonMediaconnect/Models/DisconnectEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DisconnectEndpointsError](src/AmazonMediaconnect/Errors/DisconnectEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisconnectEndpointsResponse, DisconnectEndpointsError&gt;&gt; DisconnectEndpointsAsResult(DisconnectEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRouterInputSourceMetadataResponse&gt; GetRouterInputSourceMetadata(GetRouterInputSourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed metadata information about a specific router input source, including stream details and connection state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRouterInputSourceMetadata(new GetRouterInputSourceMetadataRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetRouterInputSourceMetadataResponse
}
catch (ApiException<GetRouterInputSourceMetadataError> ex)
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
var result = await client.Operations.GetRouterInputSourceMetadataAsResult(new GetRouterInputSourceMetadataRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRouterInputSourceMetadataResponse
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

<code>[GetRouterInputSourceMetadataRequest](src/AmazonMediaconnect/Requests/Operations/GetRouterInputSourceMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRouterInputSourceMetadataResponse](src/AmazonMediaconnect/Models/GetRouterInputSourceMetadataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetRouterInputSourceMetadataError](src/AmazonMediaconnect/Errors/GetRouterInputSourceMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRouterInputSourceMetadataResponse, GetRouterInputSourceMetadataError&gt;&gt; GetRouterInputSourceMetadataAsResult(GetRouterInputSourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRouterInputThumbnailResponse&gt; GetRouterInputThumbnail(GetRouterInputThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the thumbnail for a router input in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRouterInputThumbnail(new GetRouterInputThumbnailRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetRouterInputThumbnailResponse
}
catch (ApiException<GetRouterInputThumbnailError> ex)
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
var result = await client.Operations.GetRouterInputThumbnailAsResult(new GetRouterInputThumbnailRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRouterInputThumbnailResponse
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

<code>[GetRouterInputThumbnailRequest](src/AmazonMediaconnect/Requests/Operations/GetRouterInputThumbnailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRouterInputThumbnailResponse](src/AmazonMediaconnect/Models/GetRouterInputThumbnailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetRouterInputThumbnailError](src/AmazonMediaconnect/Errors/GetRouterInputThumbnailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRouterInputThumbnailResponse, GetRouterInputThumbnailError&gt;&gt; GetRouterInputThumbnailAsResult(GetRouterInputThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRouterInputsResponse&gt; ListRouterInputs(ListRouterInputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of router inputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRouterInputs(new ListRouterInputsRequest());
    // TODO: Handle 'response' of type ListRouterInputsResponse
}
catch (ApiException<ListRouterInputsError> ex)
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
var result = await client.Operations.ListRouterInputsAsResult(new ListRouterInputsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRouterInputsResponse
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

<code>[ListRouterInputsRequest](src/AmazonMediaconnect/Requests/Operations/ListRouterInputsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRouterInputsResponse](src/AmazonMediaconnect/Models/ListRouterInputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListRouterInputsError](src/AmazonMediaconnect/Errors/ListRouterInputsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRouterInputsResponse, ListRouterInputsError&gt;&gt; ListRouterInputsAsResult(ListRouterInputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRouterNetworkInterfacesResponse&gt; ListRouterNetworkInterfaces(ListRouterNetworkInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of router network interfaces in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRouterNetworkInterfaces(new ListRouterNetworkInterfacesRequest());
    // TODO: Handle 'response' of type ListRouterNetworkInterfacesResponse
}
catch (ApiException<ListRouterNetworkInterfacesError> ex)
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
var result = await client.Operations.ListRouterNetworkInterfacesAsResult(new ListRouterNetworkInterfacesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRouterNetworkInterfacesResponse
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

<code>[ListRouterNetworkInterfacesRequest](src/AmazonMediaconnect/Requests/Operations/ListRouterNetworkInterfacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRouterNetworkInterfacesResponse](src/AmazonMediaconnect/Models/ListRouterNetworkInterfacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListRouterNetworkInterfacesError](src/AmazonMediaconnect/Errors/ListRouterNetworkInterfacesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRouterNetworkInterfacesResponse, ListRouterNetworkInterfacesError&gt;&gt; ListRouterNetworkInterfacesAsResult(ListRouterNetworkInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRouterOutputsResponse&gt; ListRouterOutputs(ListRouterOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of router outputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRouterOutputs(new ListRouterOutputsRequest());
    // TODO: Handle 'response' of type ListRouterOutputsResponse
}
catch (ApiException<ListRouterOutputsError> ex)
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
var result = await client.Operations.ListRouterOutputsAsResult(new ListRouterOutputsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRouterOutputsResponse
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

<code>[ListRouterOutputsRequest](src/AmazonMediaconnect/Requests/Operations/ListRouterOutputsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRouterOutputsResponse](src/AmazonMediaconnect/Models/ListRouterOutputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListRouterOutputsError](src/AmazonMediaconnect/Errors/ListRouterOutputsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRouterOutputsResponse, ListRouterOutputsError&gt;&gt; ListRouterOutputsAsResult(ListRouterOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSourceEndpointsResponse&gt; ListSourceEndpoints(ListSourceEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the source endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSourceEndpoints(new ListSourceEndpointsRequest());
    // TODO: Handle 'response' of type ListSourceEndpointsResponse
}
catch (ApiException<ListSourceEndpointsError> ex)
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
var result = await client.Operations.ListSourceEndpointsAsResult(new ListSourceEndpointsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSourceEndpointsResponse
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

<code>[ListSourceEndpointsRequest](src/AmazonMediaconnect/Requests/Operations/ListSourceEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSourceEndpointsResponse](src/AmazonMediaconnect/Models/ListSourceEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListSourceEndpointsError](src/AmazonMediaconnect/Errors/ListSourceEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSourceEndpointsResponse, ListSourceEndpointsError&gt;&gt; ListSourceEndpointsAsResult(ListSourceEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowVpcInterfaceResponse&gt; RemoveFlowVpcInterface2(RemoveFlowVpcInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a VPC Interface from an existing flow. This request can be made only on a VPC interface that does not have a Source or Output associated with it. If the VPC interface is referenced by a Source or Output, you must first delete or update the Source or Output to no longer reference the VPC interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveFlowVpcInterface2(new RemoveFlowVpcInterface2Request
    {
        FlowArn = "some example string",
        VpcInterfaceName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowVpcInterfaceResponse
}
catch (ApiException<RemoveFlowVpcInterface2Error> ex)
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
var result = await client.Operations.RemoveFlowVpcInterface2AsResult(new RemoveFlowVpcInterface2Request
{
    FlowArn = "some example string",
    VpcInterfaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowVpcInterfaceResponse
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

<code>[RemoveFlowVpcInterface2Request](src/AmazonMediaconnect/Requests/Operations/RemoveFlowVpcInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowVpcInterfaceResponse](src/AmazonMediaconnect/Models/RemoveFlowVpcInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowVpcInterface2Error](src/AmazonMediaconnect/Errors/RemoveFlowVpcInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowVpcInterfaceResponse, RemoveFlowVpcInterface2Error&gt;&gt; RemoveFlowVpcInterface2AsResult(RemoveFlowVpcInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeStateResponse&gt; UpdateBridgeState2(UpdateBridgeState2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the bridge state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateBridgeState2(new UpdateBridgeState2Request
    {
        BridgeArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBridgeStateResponse
}
catch (ApiException<UpdateBridgeState2Error> ex)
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
var result = await client.Operations.UpdateBridgeState2AsResult(new UpdateBridgeState2Request
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeStateResponse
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

<code>[UpdateBridgeState2Request](src/AmazonMediaconnect/Requests/Operations/UpdateBridgeState2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeStateResponse](src/AmazonMediaconnect/Models/UpdateBridgeStateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeState2Error](src/AmazonMediaconnect/Errors/UpdateBridgeState2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeStateResponse, UpdateBridgeState2Error&gt;&gt; UpdateBridgeState2AsResult(UpdateBridgeState2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Outputs

> Source: [Outputs](src/AmazonMediaconnect/Api/Outputs.cs)

<details>
<summary><code>Task&lt;AddBridgeOutputsResponse&gt; AddBridgeOutputs2(AddBridgeOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds outputs to an existing bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outputs.AddBridgeOutputs2(new AddBridgeOutputs2Request
    {
        BridgeArn = "some example string",
    });
    // TODO: Handle 'response' of type AddBridgeOutputsResponse
}
catch (ApiException<AddBridgeOutputs2Error> ex)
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
var result = await client.Outputs.AddBridgeOutputs2AsResult(new AddBridgeOutputs2Request
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddBridgeOutputsResponse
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

<code>[AddBridgeOutputs2Request](src/AmazonMediaconnect/Requests/Outputs/AddBridgeOutputs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddBridgeOutputsResponse](src/AmazonMediaconnect/Models/AddBridgeOutputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddBridgeOutputs2Error](src/AmazonMediaconnect/Errors/AddBridgeOutputs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddBridgeOutputsResponse, AddBridgeOutputs2Error&gt;&gt; AddBridgeOutputs2AsResult(AddBridgeOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddFlowOutputsResponse&gt; AddFlowOutputs2(AddFlowOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds outputs to an existing flow. You can create up to 50 outputs per flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outputs.AddFlowOutputs2(new AddFlowOutputs2Request { FlowArn = "some example string" });
    // TODO: Handle 'response' of type AddFlowOutputsResponse
}
catch (ApiException<AddFlowOutputs2Error> ex)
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
var result = await client.Outputs.AddFlowOutputs2AsResult(new AddFlowOutputs2Request
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowOutputsResponse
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

<code>[AddFlowOutputs2Request](src/AmazonMediaconnect/Requests/Outputs/AddFlowOutputs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowOutputsResponse](src/AmazonMediaconnect/Models/AddFlowOutputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowOutputs2Error](src/AmazonMediaconnect/Errors/AddFlowOutputs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowOutputsResponse, AddFlowOutputs2Error&gt;&gt; AddFlowOutputs2AsResult(AddFlowOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveBridgeOutputResponse&gt; RemoveBridgeOutput2(RemoveBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an output from a bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outputs.RemoveBridgeOutput2(new RemoveBridgeOutput2Request
    {
        BridgeArn = "some example string",
        OutputName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveBridgeOutputResponse
}
catch (ApiException<RemoveBridgeOutput2Error> ex)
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
var result = await client.Outputs.RemoveBridgeOutput2AsResult(new RemoveBridgeOutput2Request
{
    BridgeArn = "some example string",
    OutputName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveBridgeOutputResponse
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

<code>[RemoveBridgeOutput2Request](src/AmazonMediaconnect/Requests/Outputs/RemoveBridgeOutput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveBridgeOutputResponse](src/AmazonMediaconnect/Models/RemoveBridgeOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveBridgeOutput2Error](src/AmazonMediaconnect/Errors/RemoveBridgeOutput2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveBridgeOutputResponse, RemoveBridgeOutput2Error&gt;&gt; RemoveBridgeOutput2AsResult(RemoveBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowOutputResponse&gt; RemoveFlowOutput2(RemoveFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an output from an existing flow. This request can be made only on an output that does not have an entitlement associated with it. If the output has an entitlement, you must revoke the entitlement instead. When an entitlement is revoked from a flow, the service automatically removes the associated output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outputs.RemoveFlowOutput2(new RemoveFlowOutput2Request
    {
        FlowArn = "some example string",
        OutputArn = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowOutputResponse
}
catch (ApiException<RemoveFlowOutput2Error> ex)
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
var result = await client.Outputs.RemoveFlowOutput2AsResult(new RemoveFlowOutput2Request
{
    FlowArn = "some example string",
    OutputArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowOutputResponse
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

<code>[RemoveFlowOutput2Request](src/AmazonMediaconnect/Requests/Outputs/RemoveFlowOutput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowOutputResponse](src/AmazonMediaconnect/Models/RemoveFlowOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowOutput2Error](src/AmazonMediaconnect/Errors/RemoveFlowOutput2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowOutputResponse, RemoveFlowOutput2Error&gt;&gt; RemoveFlowOutput2AsResult(RemoveFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeOutputResponse&gt; UpdateBridgeOutput2(UpdateBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing bridge output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outputs.UpdateBridgeOutput2(new UpdateBridgeOutput2Request
    {
        BridgeArn = "some example string",
        OutputName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBridgeOutputResponse
}
catch (ApiException<UpdateBridgeOutput2Error> ex)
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
var result = await client.Outputs.UpdateBridgeOutput2AsResult(new UpdateBridgeOutput2Request
{
    BridgeArn = "some example string",
    OutputName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeOutputResponse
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

<code>[UpdateBridgeOutput2Request](src/AmazonMediaconnect/Requests/Outputs/UpdateBridgeOutput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeOutputResponse](src/AmazonMediaconnect/Models/UpdateBridgeOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeOutput2Error](src/AmazonMediaconnect/Errors/UpdateBridgeOutput2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeOutputResponse, UpdateBridgeOutput2Error&gt;&gt; UpdateBridgeOutput2AsResult(UpdateBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowOutputResponse&gt; UpdateFlowOutput2(UpdateFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing flow output.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outputs.UpdateFlowOutput2(new UpdateFlowOutput2Request
    {
        FlowArn = "some example string",
        OutputArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowOutputResponse
}
catch (ApiException<UpdateFlowOutput2Error> ex)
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
var result = await client.Outputs.UpdateFlowOutput2AsResult(new UpdateFlowOutput2Request
{
    FlowArn = "some example string",
    OutputArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowOutputResponse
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

<code>[UpdateFlowOutput2Request](src/AmazonMediaconnect/Requests/Outputs/UpdateFlowOutput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowOutputResponse](src/AmazonMediaconnect/Models/UpdateFlowOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowOutput2Error](src/AmazonMediaconnect/Errors/UpdateFlowOutput2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowOutputResponse, UpdateFlowOutput2Error&gt;&gt; UpdateFlowOutput2AsResult(UpdateFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Reservations

> Source: [Reservations](src/AmazonMediaconnect/Api/Reservations.cs)

<details>
<summary><code>Task&lt;DescribeReservationResponse&gt; DescribeReservation(DescribeReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of a reservation. The response includes the reservation name, state, start date and time, and the details of the offering that make up the rest of the reservation (such as price, duration, and outbound bandwidth).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reservations.DescribeReservation(new DescribeReservationRequest
    {
        ReservationArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeReservationResponse
}
catch (ApiException<DescribeReservationError> ex)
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
var result = await client.Reservations.DescribeReservationAsResult(new DescribeReservationRequest
{
    ReservationArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeReservationResponse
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

<code>[DescribeReservationRequest](src/AmazonMediaconnect/Requests/Reservations/DescribeReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReservationResponse](src/AmazonMediaconnect/Models/DescribeReservationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DescribeReservationError](src/AmazonMediaconnect/Errors/DescribeReservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeReservationResponse, DescribeReservationError&gt;&gt; DescribeReservationAsResult(DescribeReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReservationsResponse&gt; ListReservations(ListReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of all reservations that have been purchased by this account in the current Amazon Web Services Region. This list includes all reservations in all states (such as active and expired).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reservations.ListReservations(new ListReservationsRequest());
    // TODO: Handle 'response' of type ListReservationsResponse
}
catch (ApiException<ListReservationsError> ex)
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
var result = await client.Reservations.ListReservationsAsResult(new ListReservationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReservationsResponse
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

<code>[ListReservationsRequest](src/AmazonMediaconnect/Requests/Reservations/ListReservationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReservationsResponse](src/AmazonMediaconnect/Models/ListReservationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListReservationsError](src/AmazonMediaconnect/Errors/ListReservationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReservationsResponse, ListReservationsError&gt;&gt; ListReservationsAsResult(ListReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RouterinputApi

> Source: [RouterinputApi](src/AmazonMediaconnect/Api/RouterinputApi.cs)

<details>
<summary><code>Task&lt;BatchGetRouterInputResponse&gt; BatchGetRouterInput2(BatchGetRouterInput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple router inputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.BatchGetRouterInput2(new BatchGetRouterInput2Request
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetRouterInputResponse
}
catch (ApiException<BatchGetRouterInput2Error> ex)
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
var result = await client.RouterinputApi.BatchGetRouterInput2AsResult(new BatchGetRouterInput2Request
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRouterInputResponse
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

<code>[BatchGetRouterInput2Request](src/AmazonMediaconnect/Requests/RouterinputApi/BatchGetRouterInput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRouterInputResponse](src/AmazonMediaconnect/Models/BatchGetRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetRouterInput2Error](src/AmazonMediaconnect/Errors/BatchGetRouterInput2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRouterInputResponse, BatchGetRouterInput2Error&gt;&gt; BatchGetRouterInput2AsResult(BatchGetRouterInput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRouterInputResponse&gt; CreateRouterInput(CreateRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new router input in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.CreateRouterInput(new CreateRouterInputRequest());
    // TODO: Handle 'response' of type CreateRouterInputResponse
}
catch (ApiException<CreateRouterInputError> ex)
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
var result = await client.RouterinputApi.CreateRouterInputAsResult(new CreateRouterInputRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRouterInputResponse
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

<code>[CreateRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/CreateRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRouterInputResponse](src/AmazonMediaconnect/Models/CreateRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[CreateRouterInputError](src/AmazonMediaconnect/Errors/CreateRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRouterInputResponse, CreateRouterInputError&gt;&gt; CreateRouterInputAsResult(CreateRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRouterInputResponse&gt; DeleteRouterInput(DeleteRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a router input from AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.DeleteRouterInput(new DeleteRouterInputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRouterInputResponse
}
catch (ApiException<DeleteRouterInputError> ex)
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
var result = await client.RouterinputApi.DeleteRouterInputAsResult(new DeleteRouterInputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteRouterInputResponse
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

<code>[DeleteRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/DeleteRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRouterInputResponse](src/AmazonMediaconnect/Models/DeleteRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeleteRouterInputError](src/AmazonMediaconnect/Errors/DeleteRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteRouterInputResponse, DeleteRouterInputError&gt;&gt; DeleteRouterInputAsResult(DeleteRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRouterInputResponse&gt; GetRouterInput(GetRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific router input in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.GetRouterInput(new GetRouterInputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetRouterInputResponse
}
catch (ApiException<GetRouterInputError> ex)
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
var result = await client.RouterinputApi.GetRouterInputAsResult(new GetRouterInputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRouterInputResponse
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

<code>[GetRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/GetRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRouterInputResponse](src/AmazonMediaconnect/Models/GetRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetRouterInputError](src/AmazonMediaconnect/Errors/GetRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRouterInputResponse, GetRouterInputError&gt;&gt; GetRouterInputAsResult(GetRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRouterInputsResponse&gt; ListRouterInputs2(ListRouterInputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of router inputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.ListRouterInputs2(new ListRouterInputs2Request());
    // TODO: Handle 'response' of type ListRouterInputsResponse
}
catch (ApiException<ListRouterInputs2Error> ex)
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
var result = await client.RouterinputApi.ListRouterInputs2AsResult(new ListRouterInputs2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRouterInputsResponse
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

<code>[ListRouterInputs2Request](src/AmazonMediaconnect/Requests/RouterinputApi/ListRouterInputs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRouterInputsResponse](src/AmazonMediaconnect/Models/ListRouterInputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListRouterInputs2Error](src/AmazonMediaconnect/Errors/ListRouterInputs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRouterInputsResponse, ListRouterInputs2Error&gt;&gt; ListRouterInputs2AsResult(ListRouterInputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RestartRouterInputResponse&gt; RestartRouterInput(RestartRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restarts a router input. This operation can be used to recover from errors or refresh the input state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.RestartRouterInput(new RestartRouterInputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type RestartRouterInputResponse
}
catch (ApiException<RestartRouterInputError> ex)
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
var result = await client.RouterinputApi.RestartRouterInputAsResult(new RestartRouterInputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RestartRouterInputResponse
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

<code>[RestartRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/RestartRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RestartRouterInputResponse](src/AmazonMediaconnect/Models/RestartRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RestartRouterInputError](src/AmazonMediaconnect/Errors/RestartRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RestartRouterInputResponse, RestartRouterInputError&gt;&gt; RestartRouterInputAsResult(RestartRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartRouterInputResponse&gt; StartRouterInput(StartRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a router input in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.StartRouterInput(new StartRouterInputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type StartRouterInputResponse
}
catch (ApiException<StartRouterInputError> ex)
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
var result = await client.RouterinputApi.StartRouterInputAsResult(new StartRouterInputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartRouterInputResponse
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

<code>[StartRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/StartRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartRouterInputResponse](src/AmazonMediaconnect/Models/StartRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[StartRouterInputError](src/AmazonMediaconnect/Errors/StartRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartRouterInputResponse, StartRouterInputError&gt;&gt; StartRouterInputAsResult(StartRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopRouterInputResponse&gt; StopRouterInput(StopRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a router input in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.StopRouterInput(new StopRouterInputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type StopRouterInputResponse
}
catch (ApiException<StopRouterInputError> ex)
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
var result = await client.RouterinputApi.StopRouterInputAsResult(new StopRouterInputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopRouterInputResponse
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

<code>[StopRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/StopRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopRouterInputResponse](src/AmazonMediaconnect/Models/StopRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[StopRouterInputError](src/AmazonMediaconnect/Errors/StopRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopRouterInputResponse, StopRouterInputError&gt;&gt; StopRouterInputAsResult(StopRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRouterInputResponse&gt; UpdateRouterInput(UpdateRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an existing router input in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouterinputApi.UpdateRouterInput(new UpdateRouterInputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRouterInputResponse
}
catch (ApiException<UpdateRouterInputError> ex)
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
var result = await client.RouterinputApi.UpdateRouterInputAsResult(new UpdateRouterInputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRouterInputResponse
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

<code>[UpdateRouterInputRequest](src/AmazonMediaconnect/Requests/RouterinputApi/UpdateRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRouterInputResponse](src/AmazonMediaconnect/Models/UpdateRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateRouterInputError](src/AmazonMediaconnect/Errors/UpdateRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRouterInputResponse, UpdateRouterInputError&gt;&gt; UpdateRouterInputAsResult(UpdateRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RouternetworkinterfaceApi

> Source: [RouternetworkinterfaceApi](src/AmazonMediaconnect/Api/RouternetworkinterfaceApi.cs)

<details>
<summary><code>Task&lt;BatchGetRouterNetworkInterfaceResponse&gt; BatchGetRouterNetworkInterface2(BatchGetRouterNetworkInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple router network interfaces in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouternetworkinterfaceApi.BatchGetRouterNetworkInterface2(
        new BatchGetRouterNetworkInterface2Request { Arns = ["some example string"] });
    // TODO: Handle 'response' of type BatchGetRouterNetworkInterfaceResponse
}
catch (ApiException<BatchGetRouterNetworkInterface2Error> ex)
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
var result = await client.RouternetworkinterfaceApi.BatchGetRouterNetworkInterface2AsResult(
    new BatchGetRouterNetworkInterface2Request { Arns = ["some example string"] });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRouterNetworkInterfaceResponse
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

<code>[BatchGetRouterNetworkInterface2Request](src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/BatchGetRouterNetworkInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRouterNetworkInterfaceResponse](src/AmazonMediaconnect/Models/BatchGetRouterNetworkInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetRouterNetworkInterface2Error](src/AmazonMediaconnect/Errors/BatchGetRouterNetworkInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRouterNetworkInterfaceResponse, BatchGetRouterNetworkInterface2Error&gt;&gt; BatchGetRouterNetworkInterface2AsResult(BatchGetRouterNetworkInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRouterNetworkInterfaceResponse&gt; CreateRouterNetworkInterface(CreateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new router network interface in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouternetworkinterfaceApi.CreateRouterNetworkInterface(
        new CreateRouterNetworkInterfaceRequest());
    // TODO: Handle 'response' of type CreateRouterNetworkInterfaceResponse
}
catch (ApiException<CreateRouterNetworkInterfaceError> ex)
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
var result = await client.RouternetworkinterfaceApi.CreateRouterNetworkInterfaceAsResult(
    new CreateRouterNetworkInterfaceRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRouterNetworkInterfaceResponse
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

<code>[CreateRouterNetworkInterfaceRequest](src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/CreateRouterNetworkInterfaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRouterNetworkInterfaceResponse](src/AmazonMediaconnect/Models/CreateRouterNetworkInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[CreateRouterNetworkInterfaceError](src/AmazonMediaconnect/Errors/CreateRouterNetworkInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRouterNetworkInterfaceResponse, CreateRouterNetworkInterfaceError&gt;&gt; CreateRouterNetworkInterfaceAsResult(CreateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRouterNetworkInterfaceResponse&gt; DeleteRouterNetworkInterface(DeleteRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a router network interface from AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouternetworkinterfaceApi.DeleteRouterNetworkInterface(
        new DeleteRouterNetworkInterfaceRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type DeleteRouterNetworkInterfaceResponse
}
catch (ApiException<DeleteRouterNetworkInterfaceError> ex)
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
var result = await client.RouternetworkinterfaceApi.DeleteRouterNetworkInterfaceAsResult(
    new DeleteRouterNetworkInterfaceRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteRouterNetworkInterfaceResponse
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

<code>[DeleteRouterNetworkInterfaceRequest](src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/DeleteRouterNetworkInterfaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRouterNetworkInterfaceResponse](src/AmazonMediaconnect/Models/DeleteRouterNetworkInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeleteRouterNetworkInterfaceError](src/AmazonMediaconnect/Errors/DeleteRouterNetworkInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteRouterNetworkInterfaceResponse, DeleteRouterNetworkInterfaceError&gt;&gt; DeleteRouterNetworkInterfaceAsResult(DeleteRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRouterNetworkInterfaceResponse&gt; GetRouterNetworkInterface(GetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific router network interface in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouternetworkinterfaceApi.GetRouterNetworkInterface(new GetRouterNetworkInterfaceRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetRouterNetworkInterfaceResponse
}
catch (ApiException<GetRouterNetworkInterfaceError> ex)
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
var result = await client.RouternetworkinterfaceApi.GetRouterNetworkInterfaceAsResult(
    new GetRouterNetworkInterfaceRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRouterNetworkInterfaceResponse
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

<code>[GetRouterNetworkInterfaceRequest](src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/GetRouterNetworkInterfaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRouterNetworkInterfaceResponse](src/AmazonMediaconnect/Models/GetRouterNetworkInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetRouterNetworkInterfaceError](src/AmazonMediaconnect/Errors/GetRouterNetworkInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRouterNetworkInterfaceResponse, GetRouterNetworkInterfaceError&gt;&gt; GetRouterNetworkInterfaceAsResult(GetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRouterNetworkInterfacesResponse&gt; ListRouterNetworkInterfaces2(ListRouterNetworkInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of router network interfaces in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouternetworkinterfaceApi.ListRouterNetworkInterfaces2(
        new ListRouterNetworkInterfaces2Request());
    // TODO: Handle 'response' of type ListRouterNetworkInterfacesResponse
}
catch (ApiException<ListRouterNetworkInterfaces2Error> ex)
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
var result = await client.RouternetworkinterfaceApi.ListRouterNetworkInterfaces2AsResult(
    new ListRouterNetworkInterfaces2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRouterNetworkInterfacesResponse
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

<code>[ListRouterNetworkInterfaces2Request](src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/ListRouterNetworkInterfaces2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRouterNetworkInterfacesResponse](src/AmazonMediaconnect/Models/ListRouterNetworkInterfacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListRouterNetworkInterfaces2Error](src/AmazonMediaconnect/Errors/ListRouterNetworkInterfaces2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRouterNetworkInterfacesResponse, ListRouterNetworkInterfaces2Error&gt;&gt; ListRouterNetworkInterfaces2AsResult(ListRouterNetworkInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRouterNetworkInterfaceResponse&gt; UpdateRouterNetworkInterface(UpdateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an existing router network interface in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouternetworkinterfaceApi.UpdateRouterNetworkInterface(
        new UpdateRouterNetworkInterfaceRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type UpdateRouterNetworkInterfaceResponse
}
catch (ApiException<UpdateRouterNetworkInterfaceError> ex)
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
var result = await client.RouternetworkinterfaceApi.UpdateRouterNetworkInterfaceAsResult(
    new UpdateRouterNetworkInterfaceRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRouterNetworkInterfaceResponse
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

<code>[UpdateRouterNetworkInterfaceRequest](src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/UpdateRouterNetworkInterfaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRouterNetworkInterfaceResponse](src/AmazonMediaconnect/Models/UpdateRouterNetworkInterfaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateRouterNetworkInterfaceError](src/AmazonMediaconnect/Errors/UpdateRouterNetworkInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRouterNetworkInterfaceResponse, UpdateRouterNetworkInterfaceError&gt;&gt; UpdateRouterNetworkInterfaceAsResult(UpdateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RouteroutputApi

> Source: [RouteroutputApi](src/AmazonMediaconnect/Api/RouteroutputApi.cs)

<details>
<summary><code>Task&lt;BatchGetRouterOutputResponse&gt; BatchGetRouterOutput2(BatchGetRouterOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple router outputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.BatchGetRouterOutput2(new BatchGetRouterOutput2Request
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetRouterOutputResponse
}
catch (ApiException<BatchGetRouterOutput2Error> ex)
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
var result = await client.RouteroutputApi.BatchGetRouterOutput2AsResult(new BatchGetRouterOutput2Request
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRouterOutputResponse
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

<code>[BatchGetRouterOutput2Request](src/AmazonMediaconnect/Requests/RouteroutputApi/BatchGetRouterOutput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRouterOutputResponse](src/AmazonMediaconnect/Models/BatchGetRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetRouterOutput2Error](src/AmazonMediaconnect/Errors/BatchGetRouterOutput2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRouterOutputResponse, BatchGetRouterOutput2Error&gt;&gt; BatchGetRouterOutput2AsResult(BatchGetRouterOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRouterOutputResponse&gt; CreateRouterOutput(CreateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new router output in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.CreateRouterOutput(new CreateRouterOutputRequest());
    // TODO: Handle 'response' of type CreateRouterOutputResponse
}
catch (ApiException<CreateRouterOutputError> ex)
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
var result = await client.RouteroutputApi.CreateRouterOutputAsResult(new CreateRouterOutputRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRouterOutputResponse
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

<code>[CreateRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/CreateRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRouterOutputResponse](src/AmazonMediaconnect/Models/CreateRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[CreateRouterOutputError](src/AmazonMediaconnect/Errors/CreateRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRouterOutputResponse, CreateRouterOutputError&gt;&gt; CreateRouterOutputAsResult(CreateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRouterOutputResponse&gt; DeleteRouterOutput(DeleteRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a router output from AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.DeleteRouterOutput(new DeleteRouterOutputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRouterOutputResponse
}
catch (ApiException<DeleteRouterOutputError> ex)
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
var result = await client.RouteroutputApi.DeleteRouterOutputAsResult(new DeleteRouterOutputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteRouterOutputResponse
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

<code>[DeleteRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/DeleteRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRouterOutputResponse](src/AmazonMediaconnect/Models/DeleteRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeleteRouterOutputError](src/AmazonMediaconnect/Errors/DeleteRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteRouterOutputResponse, DeleteRouterOutputError&gt;&gt; DeleteRouterOutputAsResult(DeleteRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRouterOutputResponse&gt; GetRouterOutput(GetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific router output in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.GetRouterOutput(new GetRouterOutputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetRouterOutputResponse
}
catch (ApiException<GetRouterOutputError> ex)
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
var result = await client.RouteroutputApi.GetRouterOutputAsResult(new GetRouterOutputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRouterOutputResponse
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

<code>[GetRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/GetRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRouterOutputResponse](src/AmazonMediaconnect/Models/GetRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetRouterOutputError](src/AmazonMediaconnect/Errors/GetRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRouterOutputResponse, GetRouterOutputError&gt;&gt; GetRouterOutputAsResult(GetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRouterOutputsResponse&gt; ListRouterOutputs2(ListRouterOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of router outputs in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.ListRouterOutputs2(new ListRouterOutputs2Request());
    // TODO: Handle 'response' of type ListRouterOutputsResponse
}
catch (ApiException<ListRouterOutputs2Error> ex)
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
var result = await client.RouteroutputApi.ListRouterOutputs2AsResult(new ListRouterOutputs2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRouterOutputsResponse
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

<code>[ListRouterOutputs2Request](src/AmazonMediaconnect/Requests/RouteroutputApi/ListRouterOutputs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRouterOutputsResponse](src/AmazonMediaconnect/Models/ListRouterOutputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListRouterOutputs2Error](src/AmazonMediaconnect/Errors/ListRouterOutputs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRouterOutputsResponse, ListRouterOutputs2Error&gt;&gt; ListRouterOutputs2AsResult(ListRouterOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RestartRouterOutputResponse&gt; RestartRouterOutput(RestartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restarts a router output. This operation can be used to recover from errors or refresh the output state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.RestartRouterOutput(new RestartRouterOutputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type RestartRouterOutputResponse
}
catch (ApiException<RestartRouterOutputError> ex)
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
var result = await client.RouteroutputApi.RestartRouterOutputAsResult(new RestartRouterOutputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RestartRouterOutputResponse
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

<code>[RestartRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/RestartRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RestartRouterOutputResponse](src/AmazonMediaconnect/Models/RestartRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RestartRouterOutputError](src/AmazonMediaconnect/Errors/RestartRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RestartRouterOutputResponse, RestartRouterOutputError&gt;&gt; RestartRouterOutputAsResult(RestartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartRouterOutputResponse&gt; StartRouterOutput(StartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a router output in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.StartRouterOutput(new StartRouterOutputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type StartRouterOutputResponse
}
catch (ApiException<StartRouterOutputError> ex)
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
var result = await client.RouteroutputApi.StartRouterOutputAsResult(new StartRouterOutputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartRouterOutputResponse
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

<code>[StartRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/StartRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartRouterOutputResponse](src/AmazonMediaconnect/Models/StartRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[StartRouterOutputError](src/AmazonMediaconnect/Errors/StartRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartRouterOutputResponse, StartRouterOutputError&gt;&gt; StartRouterOutputAsResult(StartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopRouterOutputResponse&gt; StopRouterOutput(StopRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a router output in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.StopRouterOutput(new StopRouterOutputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type StopRouterOutputResponse
}
catch (ApiException<StopRouterOutputError> ex)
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
var result = await client.RouteroutputApi.StopRouterOutputAsResult(new StopRouterOutputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopRouterOutputResponse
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

<code>[StopRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/StopRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopRouterOutputResponse](src/AmazonMediaconnect/Models/StopRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[StopRouterOutputError](src/AmazonMediaconnect/Errors/StopRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopRouterOutputResponse, StopRouterOutputError&gt;&gt; StopRouterOutputAsResult(StopRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TakeRouterInputResponse&gt; TakeRouterInput(TakeRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a router input with a router output in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.TakeRouterInput(new TakeRouterInputRequest
    {
        RouterOutputArn = "some example string",
    });
    // TODO: Handle 'response' of type TakeRouterInputResponse
}
catch (ApiException<TakeRouterInputError> ex)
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
var result = await client.RouteroutputApi.TakeRouterInputAsResult(new TakeRouterInputRequest
{
    RouterOutputArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TakeRouterInputResponse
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

<code>[TakeRouterInputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/TakeRouterInputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TakeRouterInputResponse](src/AmazonMediaconnect/Models/TakeRouterInputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[TakeRouterInputError](src/AmazonMediaconnect/Errors/TakeRouterInputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TakeRouterInputResponse, TakeRouterInputError&gt;&gt; TakeRouterInputAsResult(TakeRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRouterOutputResponse&gt; UpdateRouterOutput(UpdateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an existing router output in AWS Elemental MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RouteroutputApi.UpdateRouterOutput(new UpdateRouterOutputRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRouterOutputResponse
}
catch (ApiException<UpdateRouterOutputError> ex)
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
var result = await client.RouteroutputApi.UpdateRouterOutputAsResult(new UpdateRouterOutputRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRouterOutputResponse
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

<code>[UpdateRouterOutputRequest](src/AmazonMediaconnect/Requests/RouteroutputApi/UpdateRouterOutputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRouterOutputResponse](src/AmazonMediaconnect/Models/UpdateRouterOutputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateRouterOutputError](src/AmazonMediaconnect/Errors/UpdateRouterOutputError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRouterOutputResponse, UpdateRouterOutputError&gt;&gt; UpdateRouterOutputAsResult(UpdateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SourceApi

> Source: [SourceApi](src/AmazonMediaconnect/Api/SourceApi.cs)

<details>
<summary><code>Task&lt;AddFlowSourcesResponse&gt; AddFlowSources2(AddFlowSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds sources to a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceApi.AddFlowSources2(new AddFlowSources2Request
    {
        FlowArn = "some example string",
    });
    // TODO: Handle 'response' of type AddFlowSourcesResponse
}
catch (ApiException<AddFlowSources2Error> ex)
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
var result = await client.SourceApi.AddFlowSources2AsResult(new AddFlowSources2Request
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowSourcesResponse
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

<code>[AddFlowSources2Request](src/AmazonMediaconnect/Requests/SourceApi/AddFlowSources2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowSourcesResponse](src/AmazonMediaconnect/Models/AddFlowSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowSources2Error](src/AmazonMediaconnect/Errors/AddFlowSources2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowSourcesResponse, AddFlowSources2Error&gt;&gt; AddFlowSources2AsResult(AddFlowSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowSourceResponse&gt; RemoveFlowSource2(RemoveFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceApi.RemoveFlowSource2(new RemoveFlowSource2Request
    {
        FlowArn = "some example string",
        SourceArn = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowSourceResponse
}
catch (ApiException<RemoveFlowSource2Error> ex)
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
var result = await client.SourceApi.RemoveFlowSource2AsResult(new RemoveFlowSource2Request
{
    FlowArn = "some example string",
    SourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowSourceResponse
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

<code>[RemoveFlowSource2Request](src/AmazonMediaconnect/Requests/SourceApi/RemoveFlowSource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowSourceResponse](src/AmazonMediaconnect/Models/RemoveFlowSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowSource2Error](src/AmazonMediaconnect/Errors/RemoveFlowSource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowSourceResponse, RemoveFlowSource2Error&gt;&gt; RemoveFlowSource2AsResult(RemoveFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowSourceResponse&gt; UpdateFlowSource2(UpdateFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceApi.UpdateFlowSource2(new UpdateFlowSource2Request
    {
        FlowArn = "some example string",
        SourceArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowSourceResponse
}
catch (ApiException<UpdateFlowSource2Error> ex)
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
var result = await client.SourceApi.UpdateFlowSource2AsResult(new UpdateFlowSource2Request
{
    FlowArn = "some example string",
    SourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowSourceResponse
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

<code>[UpdateFlowSource2Request](src/AmazonMediaconnect/Requests/SourceApi/UpdateFlowSource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowSourceResponse](src/AmazonMediaconnect/Models/UpdateFlowSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowSource2Error](src/AmazonMediaconnect/Errors/UpdateFlowSource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowSourceResponse, UpdateFlowSource2Error&gt;&gt; UpdateFlowSource2AsResult(UpdateFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SourceendpointApi

> Source: [SourceendpointApi](src/AmazonMediaconnect/Api/SourceendpointApi.cs)

<details>
<summary><code>Task&lt;BatchGetSourceEndpointResponse&gt; BatchGetSourceEndpoint2(BatchGetSourceEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about multiple source endpoints in a single request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceendpointApi.BatchGetSourceEndpoint2(new BatchGetSourceEndpoint2Request
    {
        Arns = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchGetSourceEndpointResponse
}
catch (ApiException<BatchGetSourceEndpoint2Error> ex)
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
var result = await client.SourceendpointApi.BatchGetSourceEndpoint2AsResult(new BatchGetSourceEndpoint2Request
{
    Arns = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetSourceEndpointResponse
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

<code>[BatchGetSourceEndpoint2Request](src/AmazonMediaconnect/Requests/SourceendpointApi/BatchGetSourceEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetSourceEndpointResponse](src/AmazonMediaconnect/Models/BatchGetSourceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[BatchGetSourceEndpoint2Error](src/AmazonMediaconnect/Errors/BatchGetSourceEndpoint2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetSourceEndpointResponse, BatchGetSourceEndpoint2Error&gt;&gt; BatchGetSourceEndpoint2AsResult(BatchGetSourceEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeregisterSourceEndpointResponse&gt; DeregisterSourceEndpoint(DeregisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters a source endpoint from MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceendpointApi.DeregisterSourceEndpoint(new DeregisterSourceEndpointRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DeregisterSourceEndpointResponse
}
catch (ApiException<DeregisterSourceEndpointError> ex)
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
var result = await client.SourceendpointApi.DeregisterSourceEndpointAsResult(new DeregisterSourceEndpointRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeregisterSourceEndpointResponse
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

<code>[DeregisterSourceEndpointRequest](src/AmazonMediaconnect/Requests/SourceendpointApi/DeregisterSourceEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeregisterSourceEndpointResponse](src/AmazonMediaconnect/Models/DeregisterSourceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[DeregisterSourceEndpointError](src/AmazonMediaconnect/Errors/DeregisterSourceEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeregisterSourceEndpointResponse, DeregisterSourceEndpointError&gt;&gt; DeregisterSourceEndpointAsResult(DeregisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSourceEndpointResponse&gt; GetSourceEndpoint(GetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a source endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceendpointApi.GetSourceEndpoint(new GetSourceEndpointRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetSourceEndpointResponse
}
catch (ApiException<GetSourceEndpointError> ex)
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
var result = await client.SourceendpointApi.GetSourceEndpointAsResult(new GetSourceEndpointRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSourceEndpointResponse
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

<code>[GetSourceEndpointRequest](src/AmazonMediaconnect/Requests/SourceendpointApi/GetSourceEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSourceEndpointResponse](src/AmazonMediaconnect/Models/GetSourceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[GetSourceEndpointError](src/AmazonMediaconnect/Errors/GetSourceEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSourceEndpointResponse, GetSourceEndpointError&gt;&gt; GetSourceEndpointAsResult(GetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSourceEndpointsResponse&gt; ListSourceEndpoints2(ListSourceEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the source endpoints in your account. The results are paginated. Use the NextToken value that's returned to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceendpointApi.ListSourceEndpoints2(new ListSourceEndpoints2Request());
    // TODO: Handle 'response' of type ListSourceEndpointsResponse
}
catch (ApiException<ListSourceEndpoints2Error> ex)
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
var result = await client.SourceendpointApi.ListSourceEndpoints2AsResult(new ListSourceEndpoints2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSourceEndpointsResponse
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

<code>[ListSourceEndpoints2Request](src/AmazonMediaconnect/Requests/SourceendpointApi/ListSourceEndpoints2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSourceEndpointsResponse](src/AmazonMediaconnect/Models/ListSourceEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListSourceEndpoints2Error](src/AmazonMediaconnect/Errors/ListSourceEndpoints2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSourceEndpointsResponse, ListSourceEndpoints2Error&gt;&gt; ListSourceEndpoints2AsResult(ListSourceEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterSourceEndpointResponse&gt; RegisterSourceEndpoint(RegisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a new source endpoint in MediaConnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceendpointApi.RegisterSourceEndpoint(new RegisterSourceEndpointRequest());
    // TODO: Handle 'response' of type RegisterSourceEndpointResponse
}
catch (ApiException<RegisterSourceEndpointError> ex)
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
var result = await client.SourceendpointApi.RegisterSourceEndpointAsResult(new RegisterSourceEndpointRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterSourceEndpointResponse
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

<code>[RegisterSourceEndpointRequest](src/AmazonMediaconnect/Requests/SourceendpointApi/RegisterSourceEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterSourceEndpointResponse](src/AmazonMediaconnect/Models/RegisterSourceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RegisterSourceEndpointError](src/AmazonMediaconnect/Errors/RegisterSourceEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterSourceEndpointResponse, RegisterSourceEndpointError&gt;&gt; RegisterSourceEndpointAsResult(RegisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSourceEndpointResponse&gt; UpdateSourceEndpoint(UpdateSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a source endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceendpointApi.UpdateSourceEndpoint(new UpdateSourceEndpointRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSourceEndpointResponse
}
catch (ApiException<UpdateSourceEndpointError> ex)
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
var result = await client.SourceendpointApi.UpdateSourceEndpointAsResult(new UpdateSourceEndpointRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSourceEndpointResponse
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

<code>[UpdateSourceEndpointRequest](src/AmazonMediaconnect/Requests/SourceendpointApi/UpdateSourceEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSourceEndpointResponse](src/AmazonMediaconnect/Models/UpdateSourceEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateSourceEndpointError](src/AmazonMediaconnect/Errors/UpdateSourceEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSourceEndpointResponse, UpdateSourceEndpointError&gt;&gt; UpdateSourceEndpointAsResult(UpdateSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sources

> Source: [Sources](src/AmazonMediaconnect/Api/Sources.cs)

<details>
<summary><code>Task&lt;AddBridgeSourcesResponse&gt; AddBridgeSources2(AddBridgeSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds sources to an existing bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sources.AddBridgeSources2(new AddBridgeSources2Request
    {
        BridgeArn = "some example string",
    });
    // TODO: Handle 'response' of type AddBridgeSourcesResponse
}
catch (ApiException<AddBridgeSources2Error> ex)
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
var result = await client.Sources.AddBridgeSources2AsResult(new AddBridgeSources2Request
{
    BridgeArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddBridgeSourcesResponse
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

<code>[AddBridgeSources2Request](src/AmazonMediaconnect/Requests/Sources/AddBridgeSources2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddBridgeSourcesResponse](src/AmazonMediaconnect/Models/AddBridgeSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddBridgeSources2Error](src/AmazonMediaconnect/Errors/AddBridgeSources2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddBridgeSourcesResponse, AddBridgeSources2Error&gt;&gt; AddBridgeSources2AsResult(AddBridgeSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddFlowSourcesResponse&gt; AddFlowSources3(AddFlowSources3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds sources to a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sources.AddFlowSources3(new AddFlowSources3Request { FlowArn = "some example string" });
    // TODO: Handle 'response' of type AddFlowSourcesResponse
}
catch (ApiException<AddFlowSources3Error> ex)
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
var result = await client.Sources.AddFlowSources3AsResult(new AddFlowSources3Request
{
    FlowArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddFlowSourcesResponse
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

<code>[AddFlowSources3Request](src/AmazonMediaconnect/Requests/Sources/AddFlowSources3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddFlowSourcesResponse](src/AmazonMediaconnect/Models/AddFlowSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[AddFlowSources3Error](src/AmazonMediaconnect/Errors/AddFlowSources3Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddFlowSourcesResponse, AddFlowSources3Error&gt;&gt; AddFlowSources3AsResult(AddFlowSources3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveBridgeSourceResponse&gt; RemoveBridgeSource2(RemoveBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source from a bridge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sources.RemoveBridgeSource2(new RemoveBridgeSource2Request
    {
        BridgeArn = "some example string",
        SourceName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveBridgeSourceResponse
}
catch (ApiException<RemoveBridgeSource2Error> ex)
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
var result = await client.Sources.RemoveBridgeSource2AsResult(new RemoveBridgeSource2Request
{
    BridgeArn = "some example string",
    SourceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveBridgeSourceResponse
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

<code>[RemoveBridgeSource2Request](src/AmazonMediaconnect/Requests/Sources/RemoveBridgeSource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveBridgeSourceResponse](src/AmazonMediaconnect/Models/RemoveBridgeSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveBridgeSource2Error](src/AmazonMediaconnect/Errors/RemoveBridgeSource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveBridgeSourceResponse, RemoveBridgeSource2Error&gt;&gt; RemoveBridgeSource2AsResult(RemoveBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveFlowSourceResponse&gt; RemoveFlowSource3(RemoveFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source from an existing flow. This request can be made only if there is more than one source on the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sources.RemoveFlowSource3(new RemoveFlowSource3Request
    {
        FlowArn = "some example string",
        SourceArn = "some example string",
    });
    // TODO: Handle 'response' of type RemoveFlowSourceResponse
}
catch (ApiException<RemoveFlowSource3Error> ex)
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
var result = await client.Sources.RemoveFlowSource3AsResult(new RemoveFlowSource3Request
{
    FlowArn = "some example string",
    SourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveFlowSourceResponse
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

<code>[RemoveFlowSource3Request](src/AmazonMediaconnect/Requests/Sources/RemoveFlowSource3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveFlowSourceResponse](src/AmazonMediaconnect/Models/RemoveFlowSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[RemoveFlowSource3Error](src/AmazonMediaconnect/Errors/RemoveFlowSource3Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveFlowSourceResponse, RemoveFlowSource3Error&gt;&gt; RemoveFlowSource3AsResult(RemoveFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBridgeSourceResponse&gt; UpdateBridgeSource2(UpdateBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing bridge source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sources.UpdateBridgeSource2(new UpdateBridgeSource2Request
    {
        BridgeArn = "some example string",
        SourceName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBridgeSourceResponse
}
catch (ApiException<UpdateBridgeSource2Error> ex)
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
var result = await client.Sources.UpdateBridgeSource2AsResult(new UpdateBridgeSource2Request
{
    BridgeArn = "some example string",
    SourceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateBridgeSourceResponse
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

<code>[UpdateBridgeSource2Request](src/AmazonMediaconnect/Requests/Sources/UpdateBridgeSource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBridgeSourceResponse](src/AmazonMediaconnect/Models/UpdateBridgeSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateBridgeSource2Error](src/AmazonMediaconnect/Errors/UpdateBridgeSource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateBridgeSourceResponse, UpdateBridgeSource2Error&gt;&gt; UpdateBridgeSource2AsResult(UpdateBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowSourceResponse&gt; UpdateFlowSource3(UpdateFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the source of a flow. Because UpdateFlowSources and UpdateFlow are separate operations, you can't change both the source type AND the flow size in a single request. If you have a MEDIUM flow and you want to change the flow source to NDI®: First, use the UpdateFlow operation to upgrade the flow size to LARGE. After that, you can then use the UpdateFlowSource operation to configure the NDI source. If you're switching from an NDI source to a transport stream (TS) source and want to downgrade the flow size: First, use the UpdateFlowSource operation to change the flow source type. After that, you can then use the UpdateFlow operation to downgrade the flow size to MEDIUM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sources.UpdateFlowSource3(new UpdateFlowSource3Request
    {
        FlowArn = "some example string",
        SourceArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowSourceResponse
}
catch (ApiException<UpdateFlowSource3Error> ex)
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
var result = await client.Sources.UpdateFlowSource3AsResult(new UpdateFlowSource3Request
{
    FlowArn = "some example string",
    SourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowSourceResponse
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

<code>[UpdateFlowSource3Request](src/AmazonMediaconnect/Requests/Sources/UpdateFlowSource3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowSourceResponse](src/AmazonMediaconnect/Models/UpdateFlowSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowSource3Error](src/AmazonMediaconnect/Errors/UpdateFlowSource3Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowSourceResponse, UpdateFlowSource3Error&gt;&gt; UpdateFlowSource3AsResult(UpdateFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonMediaconnect/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForGlobalResourceResponse&gt; ListTagsForGlobalResource(ListTagsForGlobalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags associated with a global resource in AWS Elemental MediaConnect. The API supports the following global resources: router inputs, router outputs and router network interfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForGlobalResource(new ListTagsForGlobalResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForGlobalResourceResponse
}
catch (ApiException<ListTagsForGlobalResourceError> ex)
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
var result = await client.Tags.ListTagsForGlobalResourceAsResult(new ListTagsForGlobalResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForGlobalResourceResponse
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

<code>[ListTagsForGlobalResourceRequest](src/AmazonMediaconnect/Requests/Tags/ListTagsForGlobalResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForGlobalResourceResponse](src/AmazonMediaconnect/Models/ListTagsForGlobalResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListTagsForGlobalResourceError](src/AmazonMediaconnect/Errors/ListTagsForGlobalResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForGlobalResourceResponse, ListTagsForGlobalResourceError&gt;&gt; ListTagsForGlobalResourceAsResult(ListTagsForGlobalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all tags on a MediaConnect resource in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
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
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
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

<code>[ListTagsForResourceRequest](src/AmazonMediaconnect/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonMediaconnect/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonMediaconnect/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagGlobalResource(TagGlobalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to a global resource in AWS Elemental MediaConnect. The API supports the following global resources: router inputs, router outputs and router network interfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagGlobalResource(new TagGlobalResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagGlobalResourceError> ex)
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
var result = await client.Tags.TagGlobalResourceAsResult(new TagGlobalResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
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

<code>[TagGlobalResourceRequest](src/AmazonMediaconnect/Requests/Tags/TagGlobalResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[TagGlobalResourceError](src/AmazonMediaconnect/Errors/TagGlobalResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, TagGlobalResourceError&gt;&gt; TagGlobalResourceAsResult(TagGlobalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified tags to a resource with the specified resourceArn in the current region. If existing tags on a resource are not specified in the request parameters, they are not changed. When a resource is deleted, the tags associated with that resource are deleted as well.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagResourceError> ex)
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
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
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

<code>[TagResourceRequest](src/AmazonMediaconnect/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonMediaconnect/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagGlobalResource(UntagGlobalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a global resource in AWS Elemental MediaConnect. The API supports the following global resources: router inputs, router outputs and router network interfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagGlobalResource(new UntagGlobalResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagGlobalResourceError> ex)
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
var result = await client.Tags.UntagGlobalResourceAsResult(new UntagGlobalResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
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

<code>[UntagGlobalResourceRequest](src/AmazonMediaconnect/Requests/Tags/UntagGlobalResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UntagGlobalResourceError](src/AmazonMediaconnect/Errors/UntagGlobalResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UntagGlobalResourceError&gt;&gt; UntagGlobalResourceAsResult(UntagGlobalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specified tags from a resource in the current region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagResourceError> ex)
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
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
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

<code>[UntagResourceRequest](src/AmazonMediaconnect/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonMediaconnect/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonMediaconnect/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

