<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonMediaconnect/Api/Operations.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddFlowVpcInterfaces2

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowVpcInterfaces2(AddFlowVpcInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowVpcInterfacesResponse`
- **Error**: `ApiException<AddFlowVpcInterfaces2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowVpcInterfaces2Request` | `src/AmazonMediaconnect/Requests/Operations/AddFlowVpcInterfaces2Request.cs` |
| `V1FlowsVpcInterfacesRequest` | `src/AmazonMediaconnect/Models/V1FlowsVpcInterfacesRequest.cs` |
| `AddFlowVpcInterfacesResponse` | `src/AmazonMediaconnect/Models/AddFlowVpcInterfacesResponse.cs` |
| `AddFlowVpcInterfaces2Error` | `src/AmazonMediaconnect/Errors/AddFlowVpcInterfaces2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### BatchGetRouterInput

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRouterInput(BatchGetRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetRouterInputResponse`
- **Error**: `ApiException<BatchGetRouterInputApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRouterInputRequest` | `src/AmazonMediaconnect/Requests/Operations/BatchGetRouterInputRequest.cs` |
| `BatchGetRouterInputResponse` | `src/AmazonMediaconnect/Models/BatchGetRouterInputResponse.cs` |
| `BatchGetRouterInputApiError` | `src/AmazonMediaconnect/Errors/BatchGetRouterInputApiError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### BatchGetRouterNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRouterNetworkInterface(BatchGetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetRouterNetworkInterfaceResponse`
- **Error**: `ApiException<BatchGetRouterNetworkInterfaceApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRouterNetworkInterfaceRequest` | `src/AmazonMediaconnect/Requests/Operations/BatchGetRouterNetworkInterfaceRequest.cs` |
| `BatchGetRouterNetworkInterfaceResponse` | `src/AmazonMediaconnect/Models/BatchGetRouterNetworkInterfaceResponse.cs` |
| `BatchGetRouterNetworkInterfaceApiError` | `src/AmazonMediaconnect/Errors/BatchGetRouterNetworkInterfaceApiError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### BatchGetRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRouterOutput(BatchGetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetRouterOutputResponse`
- **Error**: `ApiException<BatchGetRouterOutputApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRouterOutputRequest` | `src/AmazonMediaconnect/Requests/Operations/BatchGetRouterOutputRequest.cs` |
| `BatchGetRouterOutputResponse` | `src/AmazonMediaconnect/Models/BatchGetRouterOutputResponse.cs` |
| `BatchGetRouterOutputApiError` | `src/AmazonMediaconnect/Errors/BatchGetRouterOutputApiError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### BatchGetSourceEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetSourceEndpoint(BatchGetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetSourceEndpointResponse`
- **Error**: `ApiException<BatchGetSourceEndpointApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetSourceEndpointRequest` | `src/AmazonMediaconnect/Requests/Operations/BatchGetSourceEndpointRequest.cs` |
| `BatchGetSourceEndpointResponse` | `src/AmazonMediaconnect/Models/BatchGetSourceEndpointResponse.cs` |
| `BatchGetSourceEndpointApiError` | `src/AmazonMediaconnect/Errors/BatchGetSourceEndpointApiError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ConnectEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `ConnectEndpoints(ConnectEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DestinationEndpointArn`
- **Returns**: `ConnectEndpointsResponse`
- **Error**: `ApiException<ConnectEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConnectEndpointsRequest` | `src/AmazonMediaconnect/Requests/Operations/ConnectEndpointsRequest.cs` |
| `V1ConnectEndpointsRequest` | `src/AmazonMediaconnect/Models/V1ConnectEndpointsRequest.cs` |
| `ConnectEndpointsResponse` | `src/AmazonMediaconnect/Models/ConnectEndpointsResponse.cs` |
| `ConnectEndpointsError` | `src/AmazonMediaconnect/Errors/ConnectEndpointsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DescribeFlowSourceMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFlowSourceMetadata(DescribeFlowSourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `DescribeFlowSourceMetadataResponse`
- **Error**: `ApiException<DescribeFlowSourceMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFlowSourceMetadataRequest` | `src/AmazonMediaconnect/Requests/Operations/DescribeFlowSourceMetadataRequest.cs` |
| `DescribeFlowSourceMetadataResponse` | `src/AmazonMediaconnect/Models/DescribeFlowSourceMetadataResponse.cs` |
| `DescribeFlowSourceMetadataError` | `src/AmazonMediaconnect/Errors/DescribeFlowSourceMetadataError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DescribeFlowSourceThumbnail

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFlowSourceThumbnail(DescribeFlowSourceThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `DescribeFlowSourceThumbnailResponse`
- **Error**: `ApiException<DescribeFlowSourceThumbnailError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFlowSourceThumbnailRequest` | `src/AmazonMediaconnect/Requests/Operations/DescribeFlowSourceThumbnailRequest.cs` |
| `DescribeFlowSourceThumbnailResponse` | `src/AmazonMediaconnect/Models/DescribeFlowSourceThumbnailResponse.cs` |
| `DescribeFlowSourceThumbnailError` | `src/AmazonMediaconnect/Errors/DescribeFlowSourceThumbnailError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DisconnectEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DisconnectEndpoints(DisconnectEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DestinationEndpointArn`
- **Returns**: `DisconnectEndpointsResponse`
- **Error**: `ApiException<DisconnectEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectEndpointsRequest` | `src/AmazonMediaconnect/Requests/Operations/DisconnectEndpointsRequest.cs` |
| `V1DisconnectEndpointsRequest` | `src/AmazonMediaconnect/Models/V1DisconnectEndpointsRequest.cs` |
| `DisconnectEndpointsResponse` | `src/AmazonMediaconnect/Models/DisconnectEndpointsResponse.cs` |
| `DisconnectEndpointsError` | `src/AmazonMediaconnect/Errors/DisconnectEndpointsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GetRouterInputSourceMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetRouterInputSourceMetadata(GetRouterInputSourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetRouterInputSourceMetadataResponse`
- **Error**: `ApiException<GetRouterInputSourceMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRouterInputSourceMetadataRequest` | `src/AmazonMediaconnect/Requests/Operations/GetRouterInputSourceMetadataRequest.cs` |
| `GetRouterInputSourceMetadataResponse` | `src/AmazonMediaconnect/Models/GetRouterInputSourceMetadataResponse.cs` |
| `GetRouterInputSourceMetadataError` | `src/AmazonMediaconnect/Errors/GetRouterInputSourceMetadataError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GetRouterInputThumbnail

- **Auth**: `options.Sigv4`
- **Signature**: `GetRouterInputThumbnail(GetRouterInputThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetRouterInputThumbnailResponse`
- **Error**: `ApiException<GetRouterInputThumbnailError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRouterInputThumbnailRequest` | `src/AmazonMediaconnect/Requests/Operations/GetRouterInputThumbnailRequest.cs` |
| `GetRouterInputThumbnailResponse` | `src/AmazonMediaconnect/Models/GetRouterInputThumbnailResponse.cs` |
| `GetRouterInputThumbnailError` | `src/AmazonMediaconnect/Errors/GetRouterInputThumbnailError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListRouterInputs

- **Auth**: `options.Sigv4`
- **Signature**: `ListRouterInputs(ListRouterInputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRouterInputsResponse`
- **Error**: `ApiException<ListRouterInputsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRouterInputsRequest` | `src/AmazonMediaconnect/Requests/Operations/ListRouterInputsRequest.cs` |
| `V1RouterInputsRequest` | `src/AmazonMediaconnect/Models/V1RouterInputsRequest.cs` |
| `ListRouterInputsResponse` | `src/AmazonMediaconnect/Models/ListRouterInputsResponse.cs` |
| `ListRouterInputsError` | `src/AmazonMediaconnect/Errors/ListRouterInputsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListRouterNetworkInterfaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListRouterNetworkInterfaces(ListRouterNetworkInterfacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRouterNetworkInterfacesResponse`
- **Error**: `ApiException<ListRouterNetworkInterfacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRouterNetworkInterfacesRequest` | `src/AmazonMediaconnect/Requests/Operations/ListRouterNetworkInterfacesRequest.cs` |
| `V1RouterNetworkInterfacesRequest` | `src/AmazonMediaconnect/Models/V1RouterNetworkInterfacesRequest.cs` |
| `ListRouterNetworkInterfacesResponse` | `src/AmazonMediaconnect/Models/ListRouterNetworkInterfacesResponse.cs` |
| `ListRouterNetworkInterfacesError` | `src/AmazonMediaconnect/Errors/ListRouterNetworkInterfacesError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListRouterOutputs

- **Auth**: `options.Sigv4`
- **Signature**: `ListRouterOutputs(ListRouterOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRouterOutputsResponse`
- **Error**: `ApiException<ListRouterOutputsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRouterOutputsRequest` | `src/AmazonMediaconnect/Requests/Operations/ListRouterOutputsRequest.cs` |
| `V1RouterOutputsRequest` | `src/AmazonMediaconnect/Models/V1RouterOutputsRequest.cs` |
| `ListRouterOutputsResponse` | `src/AmazonMediaconnect/Models/ListRouterOutputsResponse.cs` |
| `ListRouterOutputsError` | `src/AmazonMediaconnect/Errors/ListRouterOutputsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListSourceEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourceEndpoints(ListSourceEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSourceEndpointsResponse`
- **Error**: `ApiException<ListSourceEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourceEndpointsRequest` | `src/AmazonMediaconnect/Requests/Operations/ListSourceEndpointsRequest.cs` |
| `V1SourceEndpointsRequest` | `src/AmazonMediaconnect/Models/V1SourceEndpointsRequest.cs` |
| `ListSourceEndpointsResponse` | `src/AmazonMediaconnect/Models/ListSourceEndpointsResponse.cs` |
| `ListSourceEndpointsError` | `src/AmazonMediaconnect/Errors/ListSourceEndpointsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowVpcInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowVpcInterface2(RemoveFlowVpcInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `VpcInterfaceName`
- **Returns**: `RemoveFlowVpcInterfaceResponse`
- **Error**: `ApiException<RemoveFlowVpcInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowVpcInterface2Request` | `src/AmazonMediaconnect/Requests/Operations/RemoveFlowVpcInterface2Request.cs` |
| `RemoveFlowVpcInterfaceResponse` | `src/AmazonMediaconnect/Models/RemoveFlowVpcInterfaceResponse.cs` |
| `RemoveFlowVpcInterface2Error` | `src/AmazonMediaconnect/Errors/RemoveFlowVpcInterface2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridgeState2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridgeState2(UpdateBridgeState2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `UpdateBridgeStateResponse`
- **Error**: `ApiException<UpdateBridgeState2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeState2Request` | `src/AmazonMediaconnect/Requests/Operations/UpdateBridgeState2Request.cs` |
| `V1BridgesStateRequest` | `src/AmazonMediaconnect/Models/V1BridgesStateRequest.cs` |
| `UpdateBridgeStateResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeStateResponse.cs` |
| `UpdateBridgeState2Error` | `src/AmazonMediaconnect/Errors/UpdateBridgeState2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

