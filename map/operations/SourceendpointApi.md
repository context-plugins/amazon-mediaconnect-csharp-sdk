<!-- Generated file — do not edit; regenerated with the SDK. -->

# SourceendpointApi — operations

Accessor: `client.SourceendpointApi` · Source: `src/AmazonMediaconnect/Api/SourceendpointApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetSourceEndpoint2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetSourceEndpoint2(BatchGetSourceEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetSourceEndpointResponse`
- **Result**: `Task<ApiResult<BatchGetSourceEndpointResponse, BatchGetSourceEndpoint2Error>> BatchGetSourceEndpoint2AsResult(BatchGetSourceEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetSourceEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetSourceEndpoint2Request` | `src/AmazonMediaconnect/Requests/SourceendpointApi/BatchGetSourceEndpoint2Request.cs` |
| `BatchGetSourceEndpointResponse` | `src/AmazonMediaconnect/Models/BatchGetSourceEndpointResponse.cs` |
| `BatchGetSourceEndpoint2Error` | `src/AmazonMediaconnect/Errors/BatchGetSourceEndpoint2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DeregisterSourceEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterSourceEndpoint(DeregisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DeregisterSourceEndpointResponse`
- **Result**: `Task<ApiResult<DeregisterSourceEndpointResponse, DeregisterSourceEndpointError>> DeregisterSourceEndpointAsResult(DeregisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterSourceEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterSourceEndpointRequest` | `src/AmazonMediaconnect/Requests/SourceendpointApi/DeregisterSourceEndpointRequest.cs` |
| `DeregisterSourceEndpointResponse` | `src/AmazonMediaconnect/Models/DeregisterSourceEndpointResponse.cs` |
| `DeregisterSourceEndpointError` | `src/AmazonMediaconnect/Errors/DeregisterSourceEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GetSourceEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `GetSourceEndpoint(GetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetSourceEndpointResponse`
- **Result**: `Task<ApiResult<GetSourceEndpointResponse, GetSourceEndpointError>> GetSourceEndpointAsResult(GetSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSourceEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSourceEndpointRequest` | `src/AmazonMediaconnect/Requests/SourceendpointApi/GetSourceEndpointRequest.cs` |
| `GetSourceEndpointResponse` | `src/AmazonMediaconnect/Models/GetSourceEndpointResponse.cs` |
| `GetSourceEndpointError` | `src/AmazonMediaconnect/Errors/GetSourceEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListSourceEndpoints2

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourceEndpoints2(ListSourceEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSourceEndpointsResponse`
- **Result**: `Task<ApiResult<ListSourceEndpointsResponse, ListSourceEndpoints2Error>> ListSourceEndpoints2AsResult(ListSourceEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSourceEndpoints2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourceEndpoints2Request` | `src/AmazonMediaconnect/Requests/SourceendpointApi/ListSourceEndpoints2Request.cs` |
| `V1SourceEndpointsRequest` | `src/AmazonMediaconnect/Models/V1SourceEndpointsRequest.cs` |
| `ListSourceEndpointsResponse` | `src/AmazonMediaconnect/Models/ListSourceEndpointsResponse.cs` |
| `ListSourceEndpoints2Error` | `src/AmazonMediaconnect/Errors/ListSourceEndpoints2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RegisterSourceEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterSourceEndpoint(RegisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterSourceEndpointResponse`
- **Result**: `Task<ApiResult<RegisterSourceEndpointResponse, RegisterSourceEndpointError>> RegisterSourceEndpointAsResult(RegisterSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterSourceEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSourceEndpointServiceQuotaExceededException([NotNullWhen(true)] out SourceEndpointServiceQuotaExceededException? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterSourceEndpointRequest` | `src/AmazonMediaconnect/Requests/SourceendpointApi/RegisterSourceEndpointRequest.cs` |
| `V1SourceEndpointRequest` | `src/AmazonMediaconnect/Models/V1SourceEndpointRequest.cs` |
| `RegisterSourceEndpointResponse` | `src/AmazonMediaconnect/Models/RegisterSourceEndpointResponse.cs` |
| `RegisterSourceEndpointError` | `src/AmazonMediaconnect/Errors/RegisterSourceEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `SourceEndpointServiceQuotaExceededException` | `src/AmazonMediaconnect/Models/SourceEndpointServiceQuotaExceededException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateSourceEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSourceEndpoint(UpdateSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `UpdateSourceEndpointResponse`
- **Result**: `Task<ApiResult<UpdateSourceEndpointResponse, UpdateSourceEndpointError>> UpdateSourceEndpointAsResult(UpdateSourceEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSourceEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSourceEndpointRequest` | `src/AmazonMediaconnect/Requests/SourceendpointApi/UpdateSourceEndpointRequest.cs` |
| `V1SourceEndpointRequestUpdateSourceEndpoint` | `src/AmazonMediaconnect/Models/V1SourceEndpointRequestUpdateSourceEndpoint.cs` |
| `UpdateSourceEndpointResponse` | `src/AmazonMediaconnect/Models/UpdateSourceEndpointResponse.cs` |
| `UpdateSourceEndpointError` | `src/AmazonMediaconnect/Errors/UpdateSourceEndpointError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

