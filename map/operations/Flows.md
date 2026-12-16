<!-- Generated file — do not edit; regenerated with the SDK. -->

# Flows — operations

Accessor: `client.Flows` · Source: `src/AmazonMediaconnect/Api/Flows.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddFlowMediaStreams

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowMediaStreams(AddFlowMediaStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowMediaStreamsResponse`
- **Result**: `Task<ApiResult<AddFlowMediaStreamsResponse, AddFlowMediaStreamsError>> AddFlowMediaStreamsAsResult(AddFlowMediaStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowMediaStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowMediaStreamsRequest` | `src/AmazonMediaconnect/Requests/Flows/AddFlowMediaStreamsRequest.cs` |
| `V1FlowsMediaStreamsRequest` | `src/AmazonMediaconnect/Models/V1FlowsMediaStreamsRequest.cs` |
| `AddFlowMediaStreamsResponse` | `src/AmazonMediaconnect/Models/AddFlowMediaStreamsResponse.cs` |
| `AddFlowMediaStreamsError` | `src/AmazonMediaconnect/Errors/AddFlowMediaStreamsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### AddFlowOutputs

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowOutputs(AddFlowOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowOutputsResponse`
- **Result**: `Task<ApiResult<AddFlowOutputsResponse, AddFlowOutputsError>> AddFlowOutputsAsResult(AddFlowOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowOutputsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetAddFlowOutputs420Exception([NotNullWhen(true)] out AddFlowOutputs420Exception? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowOutputsRequest` | `src/AmazonMediaconnect/Requests/Flows/AddFlowOutputsRequest.cs` |
| `V1FlowsOutputsRequest` | `src/AmazonMediaconnect/Models/V1FlowsOutputsRequest.cs` |
| `AddFlowOutputsResponse` | `src/AmazonMediaconnect/Models/AddFlowOutputsResponse.cs` |
| `AddFlowOutputsError` | `src/AmazonMediaconnect/Errors/AddFlowOutputsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `AddFlowOutputs420Exception` | `src/AmazonMediaconnect/Models/AddFlowOutputs420Exception.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### AddFlowSources

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowSources(AddFlowSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowSourcesResponse`
- **Result**: `Task<ApiResult<AddFlowSourcesResponse, AddFlowSourcesError>> AddFlowSourcesAsResult(AddFlowSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowSourcesRequest` | `src/AmazonMediaconnect/Requests/Flows/AddFlowSourcesRequest.cs` |
| `V1FlowsSourceRequest` | `src/AmazonMediaconnect/Models/V1FlowsSourceRequest.cs` |
| `AddFlowSourcesResponse` | `src/AmazonMediaconnect/Models/AddFlowSourcesResponse.cs` |
| `AddFlowSourcesError` | `src/AmazonMediaconnect/Errors/AddFlowSourcesError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### AddFlowVpcInterfaces

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowVpcInterfaces(AddFlowVpcInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowVpcInterfacesResponse`
- **Result**: `Task<ApiResult<AddFlowVpcInterfacesResponse, AddFlowVpcInterfacesError>> AddFlowVpcInterfacesAsResult(AddFlowVpcInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowVpcInterfacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowVpcInterfacesRequest` | `src/AmazonMediaconnect/Requests/Flows/AddFlowVpcInterfacesRequest.cs` |
| `V1FlowsVpcInterfacesRequest` | `src/AmazonMediaconnect/Models/V1FlowsVpcInterfacesRequest.cs` |
| `AddFlowVpcInterfacesResponse` | `src/AmazonMediaconnect/Models/AddFlowVpcInterfacesResponse.cs` |
| `AddFlowVpcInterfacesError` | `src/AmazonMediaconnect/Errors/AddFlowVpcInterfacesError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### CreateFlow

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFlow(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFlowResponse`
- **Result**: `Task<ApiResult<CreateFlowResponse, CreateFlowError>> CreateFlowAsResult(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetCreateFlow420Exception([NotNullWhen(true)] out CreateFlow420Exception? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFlowRequest` | `src/AmazonMediaconnect/Requests/Flows/CreateFlowRequest.cs` |
| `V1FlowsRequest` | `src/AmazonMediaconnect/Models/V1FlowsRequest.cs` |
| `CreateFlowResponse` | `src/AmazonMediaconnect/Models/CreateFlowResponse.cs` |
| `CreateFlowError` | `src/AmazonMediaconnect/Errors/CreateFlowError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `CreateFlow420Exception` | `src/AmazonMediaconnect/Models/CreateFlow420Exception.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DeleteFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFlow(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `DeleteFlowResponse`
- **Result**: `Task<ApiResult<DeleteFlowResponse, DeleteFlowError>> DeleteFlowAsResult(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFlowRequest` | `src/AmazonMediaconnect/Requests/Flows/DeleteFlowRequest.cs` |
| `DeleteFlowResponse` | `src/AmazonMediaconnect/Models/DeleteFlowResponse.cs` |
| `DeleteFlowError` | `src/AmazonMediaconnect/Errors/DeleteFlowError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DescribeFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFlow(DescribeFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `DescribeFlowResponse`
- **Result**: `Task<ApiResult<DescribeFlowResponse, DescribeFlowError>> DescribeFlowAsResult(DescribeFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFlowRequest` | `src/AmazonMediaconnect/Requests/Flows/DescribeFlowRequest.cs` |
| `DescribeFlowResponse` | `src/AmazonMediaconnect/Models/DescribeFlowResponse.cs` |
| `DescribeFlowError` | `src/AmazonMediaconnect/Errors/DescribeFlowError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GrantFlowEntitlements2

- **Auth**: `options.Sigv4`
- **Signature**: `GrantFlowEntitlements2(GrantFlowEntitlements2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `GrantFlowEntitlementsResponse`
- **Result**: `Task<ApiResult<GrantFlowEntitlementsResponse, GrantFlowEntitlements2Error>> GrantFlowEntitlements2AsResult(GrantFlowEntitlements2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GrantFlowEntitlements2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetGrantFlowEntitlements420Exception([NotNullWhen(true)] out GrantFlowEntitlements420Exception? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GrantFlowEntitlements2Request` | `src/AmazonMediaconnect/Requests/Flows/GrantFlowEntitlements2Request.cs` |
| `V1FlowsEntitlementsRequest` | `src/AmazonMediaconnect/Models/V1FlowsEntitlementsRequest.cs` |
| `GrantFlowEntitlementsResponse` | `src/AmazonMediaconnect/Models/GrantFlowEntitlementsResponse.cs` |
| `GrantFlowEntitlements2Error` | `src/AmazonMediaconnect/Errors/GrantFlowEntitlements2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `GrantFlowEntitlements420Exception` | `src/AmazonMediaconnect/Models/GrantFlowEntitlements420Exception.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListFlows

- **Auth**: `options.Sigv4`
- **Signature**: `ListFlows(ListFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFlowsResponse`
- **Result**: `Task<ApiResult<ListFlowsResponse, ListFlowsError>> ListFlowsAsResult(ListFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowsRequest` | `src/AmazonMediaconnect/Requests/Flows/ListFlowsRequest.cs` |
| `ListFlowsResponse` | `src/AmazonMediaconnect/Models/ListFlowsResponse.cs` |
| `ListFlowsError` | `src/AmazonMediaconnect/Errors/ListFlowsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowMediaStream

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowMediaStream(RemoveFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `MediaStreamName`
- **Returns**: `RemoveFlowMediaStreamResponse`
- **Result**: `Task<ApiResult<RemoveFlowMediaStreamResponse, RemoveFlowMediaStreamError>> RemoveFlowMediaStreamAsResult(RemoveFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowMediaStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowMediaStreamRequest` | `src/AmazonMediaconnect/Requests/Flows/RemoveFlowMediaStreamRequest.cs` |
| `RemoveFlowMediaStreamResponse` | `src/AmazonMediaconnect/Models/RemoveFlowMediaStreamResponse.cs` |
| `RemoveFlowMediaStreamError` | `src/AmazonMediaconnect/Errors/RemoveFlowMediaStreamError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowOutput

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowOutput(RemoveFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `OutputArn`
- **Returns**: `RemoveFlowOutputResponse`
- **Result**: `Task<ApiResult<RemoveFlowOutputResponse, RemoveFlowOutputError>> RemoveFlowOutputAsResult(RemoveFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowOutputRequest` | `src/AmazonMediaconnect/Requests/Flows/RemoveFlowOutputRequest.cs` |
| `RemoveFlowOutputResponse` | `src/AmazonMediaconnect/Models/RemoveFlowOutputResponse.cs` |
| `RemoveFlowOutputError` | `src/AmazonMediaconnect/Errors/RemoveFlowOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowSource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowSource(RemoveFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `SourceArn`
- **Returns**: `RemoveFlowSourceResponse`
- **Result**: `Task<ApiResult<RemoveFlowSourceResponse, RemoveFlowSourceError>> RemoveFlowSourceAsResult(RemoveFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowSourceRequest` | `src/AmazonMediaconnect/Requests/Flows/RemoveFlowSourceRequest.cs` |
| `RemoveFlowSourceResponse` | `src/AmazonMediaconnect/Models/RemoveFlowSourceResponse.cs` |
| `RemoveFlowSourceError` | `src/AmazonMediaconnect/Errors/RemoveFlowSourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowVpcInterface

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowVpcInterface(RemoveFlowVpcInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `VpcInterfaceName`
- **Returns**: `RemoveFlowVpcInterfaceResponse`
- **Result**: `Task<ApiResult<RemoveFlowVpcInterfaceResponse, RemoveFlowVpcInterfaceError>> RemoveFlowVpcInterfaceAsResult(RemoveFlowVpcInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowVpcInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowVpcInterfaceRequest` | `src/AmazonMediaconnect/Requests/Flows/RemoveFlowVpcInterfaceRequest.cs` |
| `RemoveFlowVpcInterfaceResponse` | `src/AmazonMediaconnect/Models/RemoveFlowVpcInterfaceResponse.cs` |
| `RemoveFlowVpcInterfaceError` | `src/AmazonMediaconnect/Errors/RemoveFlowVpcInterfaceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RevokeFlowEntitlement2

- **Auth**: `options.Sigv4`
- **Signature**: `RevokeFlowEntitlement2(RevokeFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntitlementArn`, `FlowArn`
- **Returns**: `RevokeFlowEntitlementResponse`
- **Result**: `Task<ApiResult<RevokeFlowEntitlementResponse, RevokeFlowEntitlement2Error>> RevokeFlowEntitlement2AsResult(RevokeFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeFlowEntitlement2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeFlowEntitlement2Request` | `src/AmazonMediaconnect/Requests/Flows/RevokeFlowEntitlement2Request.cs` |
| `RevokeFlowEntitlementResponse` | `src/AmazonMediaconnect/Models/RevokeFlowEntitlementResponse.cs` |
| `RevokeFlowEntitlement2Error` | `src/AmazonMediaconnect/Errors/RevokeFlowEntitlement2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### StartFlow

- **Auth**: `options.Sigv4`
- **Signature**: `StartFlow(StartFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `StartFlowResponse`
- **Result**: `Task<ApiResult<StartFlowResponse, StartFlowError>> StartFlowAsResult(StartFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartFlowRequest` | `src/AmazonMediaconnect/Requests/Flows/StartFlowRequest.cs` |
| `StartFlowResponse` | `src/AmazonMediaconnect/Models/StartFlowResponse.cs` |
| `StartFlowError` | `src/AmazonMediaconnect/Errors/StartFlowError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### StopFlow

- **Auth**: `options.Sigv4`
- **Signature**: `StopFlow(StopFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `StopFlowResponse`
- **Result**: `Task<ApiResult<StopFlowResponse, StopFlowError>> StopFlowAsResult(StopFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopFlowRequest` | `src/AmazonMediaconnect/Requests/Flows/StopFlowRequest.cs` |
| `StopFlowResponse` | `src/AmazonMediaconnect/Models/StopFlowResponse.cs` |
| `StopFlowError` | `src/AmazonMediaconnect/Errors/StopFlowError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlow

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlow(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `UpdateFlowResponse`
- **Result**: `Task<ApiResult<UpdateFlowResponse, UpdateFlowError>> UpdateFlowAsResult(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowRequest` | `src/AmazonMediaconnect/Requests/Flows/UpdateFlowRequest.cs` |
| `V1FlowsRequestUpdateFlow` | `src/AmazonMediaconnect/Models/V1FlowsRequestUpdateFlow.cs` |
| `UpdateFlowResponse` | `src/AmazonMediaconnect/Models/UpdateFlowResponse.cs` |
| `UpdateFlowError` | `src/AmazonMediaconnect/Errors/UpdateFlowError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowEntitlement2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowEntitlement2(UpdateFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntitlementArn`, `FlowArn`
- **Returns**: `UpdateFlowEntitlementResponse`
- **Result**: `Task<ApiResult<UpdateFlowEntitlementResponse, UpdateFlowEntitlement2Error>> UpdateFlowEntitlement2AsResult(UpdateFlowEntitlement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowEntitlement2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowEntitlement2Request` | `src/AmazonMediaconnect/Requests/Flows/UpdateFlowEntitlement2Request.cs` |
| `V1FlowsEntitlementsRequestUpdateFlowEntitlement` | `src/AmazonMediaconnect/Models/V1FlowsEntitlementsRequestUpdateFlowEntitlement.cs` |
| `UpdateFlowEntitlementResponse` | `src/AmazonMediaconnect/Models/UpdateFlowEntitlementResponse.cs` |
| `UpdateFlowEntitlement2Error` | `src/AmazonMediaconnect/Errors/UpdateFlowEntitlement2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowMediaStream

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowMediaStream(UpdateFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `MediaStreamName`
- **Returns**: `UpdateFlowMediaStreamResponse`
- **Result**: `Task<ApiResult<UpdateFlowMediaStreamResponse, UpdateFlowMediaStreamError>> UpdateFlowMediaStreamAsResult(UpdateFlowMediaStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowMediaStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowMediaStreamRequest` | `src/AmazonMediaconnect/Requests/Flows/UpdateFlowMediaStreamRequest.cs` |
| `V1FlowsMediaStreamsRequestUpdateFlowMediaStream` | `src/AmazonMediaconnect/Models/V1FlowsMediaStreamsRequestUpdateFlowMediaStream.cs` |
| `UpdateFlowMediaStreamResponse` | `src/AmazonMediaconnect/Models/UpdateFlowMediaStreamResponse.cs` |
| `UpdateFlowMediaStreamError` | `src/AmazonMediaconnect/Errors/UpdateFlowMediaStreamError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowOutput

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowOutput(UpdateFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `OutputArn`
- **Returns**: `UpdateFlowOutputResponse`
- **Result**: `Task<ApiResult<UpdateFlowOutputResponse, UpdateFlowOutputError>> UpdateFlowOutputAsResult(UpdateFlowOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowOutputRequest` | `src/AmazonMediaconnect/Requests/Flows/UpdateFlowOutputRequest.cs` |
| `V1FlowsOutputsRequestUpdateFlowOutput` | `src/AmazonMediaconnect/Models/V1FlowsOutputsRequestUpdateFlowOutput.cs` |
| `UpdateFlowOutputResponse` | `src/AmazonMediaconnect/Models/UpdateFlowOutputResponse.cs` |
| `UpdateFlowOutputError` | `src/AmazonMediaconnect/Errors/UpdateFlowOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowSource

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowSource(UpdateFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `SourceArn`
- **Returns**: `UpdateFlowSourceResponse`
- **Result**: `Task<ApiResult<UpdateFlowSourceResponse, UpdateFlowSourceError>> UpdateFlowSourceAsResult(UpdateFlowSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowSourceRequest` | `src/AmazonMediaconnect/Requests/Flows/UpdateFlowSourceRequest.cs` |
| `V1FlowsSourceRequestUpdateFlowSource` | `src/AmazonMediaconnect/Models/V1FlowsSourceRequestUpdateFlowSource.cs` |
| `UpdateFlowSourceResponse` | `src/AmazonMediaconnect/Models/UpdateFlowSourceResponse.cs` |
| `UpdateFlowSourceError` | `src/AmazonMediaconnect/Errors/UpdateFlowSourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

