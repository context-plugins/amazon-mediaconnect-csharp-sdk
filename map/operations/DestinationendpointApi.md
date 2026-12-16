<!-- Generated file — do not edit; regenerated with the SDK. -->

# DestinationendpointApi — operations

Accessor: `client.DestinationendpointApi` · Source: `src/AmazonMediaconnect/Api/DestinationendpointApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetDestinationEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDestinationEndpoint(BatchGetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetDestinationEndpointResponse`
- **Result**: `Task<ApiResult<BatchGetDestinationEndpointResponse, BatchGetDestinationEndpointApiError>> BatchGetDestinationEndpointAsResult(BatchGetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetDestinationEndpointApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDestinationEndpointRequest` | `src/AmazonMediaconnect/Requests/DestinationendpointApi/BatchGetDestinationEndpointRequest.cs` |
| `BatchGetDestinationEndpointResponse` | `src/AmazonMediaconnect/Models/BatchGetDestinationEndpointResponse.cs` |
| `BatchGetDestinationEndpointApiError` | `src/AmazonMediaconnect/Errors/BatchGetDestinationEndpointApiError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DeregisterDestinationEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterDestinationEndpoint(DeregisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DeregisterDestinationEndpointResponse`
- **Result**: `Task<ApiResult<DeregisterDestinationEndpointResponse, DeregisterDestinationEndpointError>> DeregisterDestinationEndpointAsResult(DeregisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterDestinationEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterDestinationEndpointRequest` | `src/AmazonMediaconnect/Requests/DestinationendpointApi/DeregisterDestinationEndpointRequest.cs` |
| `DeregisterDestinationEndpointResponse` | `src/AmazonMediaconnect/Models/DeregisterDestinationEndpointResponse.cs` |
| `DeregisterDestinationEndpointError` | `src/AmazonMediaconnect/Errors/DeregisterDestinationEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GetDestinationEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `GetDestinationEndpoint(GetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetDestinationEndpointResponse`
- **Result**: `Task<ApiResult<GetDestinationEndpointResponse, GetDestinationEndpointError>> GetDestinationEndpointAsResult(GetDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDestinationEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDestinationEndpointRequest` | `src/AmazonMediaconnect/Requests/DestinationendpointApi/GetDestinationEndpointRequest.cs` |
| `GetDestinationEndpointResponse` | `src/AmazonMediaconnect/Models/GetDestinationEndpointResponse.cs` |
| `GetDestinationEndpointError` | `src/AmazonMediaconnect/Errors/GetDestinationEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListDestinationEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `ListDestinationEndpoints(ListDestinationEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDestinationEndpointsResponse`
- **Result**: `Task<ApiResult<ListDestinationEndpointsResponse, ListDestinationEndpointsError>> ListDestinationEndpointsAsResult(ListDestinationEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDestinationEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDestinationEndpointsRequest` | `src/AmazonMediaconnect/Requests/DestinationendpointApi/ListDestinationEndpointsRequest.cs` |
| `V1DestinationEndpointsRequest` | `src/AmazonMediaconnect/Models/V1DestinationEndpointsRequest.cs` |
| `ListDestinationEndpointsResponse` | `src/AmazonMediaconnect/Models/ListDestinationEndpointsResponse.cs` |
| `ListDestinationEndpointsError` | `src/AmazonMediaconnect/Errors/ListDestinationEndpointsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RegisterDestinationEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterDestinationEndpoint(RegisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterDestinationEndpointResponse`
- **Result**: `Task<ApiResult<RegisterDestinationEndpointResponse, RegisterDestinationEndpointError>> RegisterDestinationEndpointAsResult(RegisterDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterDestinationEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDestinationEndpointServiceQuotaExceededException([NotNullWhen(true)] out DestinationEndpointServiceQuotaExceededException? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterDestinationEndpointRequest` | `src/AmazonMediaconnect/Requests/DestinationendpointApi/RegisterDestinationEndpointRequest.cs` |
| `V1DestinationEndpointRequest` | `src/AmazonMediaconnect/Models/V1DestinationEndpointRequest.cs` |
| `RegisterDestinationEndpointResponse` | `src/AmazonMediaconnect/Models/RegisterDestinationEndpointResponse.cs` |
| `RegisterDestinationEndpointError` | `src/AmazonMediaconnect/Errors/RegisterDestinationEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `DestinationEndpointServiceQuotaExceededException` | `src/AmazonMediaconnect/Models/DestinationEndpointServiceQuotaExceededException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateDestinationEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDestinationEndpoint(UpdateDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `UpdateDestinationEndpointResponse`
- **Result**: `Task<ApiResult<UpdateDestinationEndpointResponse, UpdateDestinationEndpointError>> UpdateDestinationEndpointAsResult(UpdateDestinationEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDestinationEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDestinationEndpointRequest` | `src/AmazonMediaconnect/Requests/DestinationendpointApi/UpdateDestinationEndpointRequest.cs` |
| `V1DestinationEndpointRequestUpdateDestinationEndpoint` | `src/AmazonMediaconnect/Models/V1DestinationEndpointRequestUpdateDestinationEndpoint.cs` |
| `UpdateDestinationEndpointResponse` | `src/AmazonMediaconnect/Models/UpdateDestinationEndpointResponse.cs` |
| `UpdateDestinationEndpointError` | `src/AmazonMediaconnect/Errors/UpdateDestinationEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

