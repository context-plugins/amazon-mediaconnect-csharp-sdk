<!-- Generated file — do not edit; regenerated with the SDK. -->

# GatewayInstances — operations

Accessor: `client.GatewayInstances` · Source: `src/AmazonMediaconnect/Api/GatewayInstances.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterGatewayInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterGatewayInstance(DeregisterGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayInstanceArn`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `DeregisterGatewayInstanceResponse`
- **Result**: `Task<ApiResult<DeregisterGatewayInstanceResponse, DeregisterGatewayInstanceError>> DeregisterGatewayInstanceAsResult(DeregisterGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterGatewayInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterGatewayInstanceRequest` | `src/AmazonMediaconnect/Requests/GatewayInstances/DeregisterGatewayInstanceRequest.cs` |
| `DeregisterGatewayInstanceResponse` | `src/AmazonMediaconnect/Models/DeregisterGatewayInstanceResponse.cs` |
| `DeregisterGatewayInstanceError` | `src/AmazonMediaconnect/Errors/DeregisterGatewayInstanceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DescribeGatewayInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGatewayInstance(DescribeGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayInstanceArn`
- **Returns**: `DescribeGatewayInstanceResponse`
- **Result**: `Task<ApiResult<DescribeGatewayInstanceResponse, DescribeGatewayInstanceError>> DescribeGatewayInstanceAsResult(DescribeGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGatewayInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGatewayInstanceRequest` | `src/AmazonMediaconnect/Requests/GatewayInstances/DescribeGatewayInstanceRequest.cs` |
| `DescribeGatewayInstanceResponse` | `src/AmazonMediaconnect/Models/DescribeGatewayInstanceResponse.cs` |
| `DescribeGatewayInstanceError` | `src/AmazonMediaconnect/Errors/DescribeGatewayInstanceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListGatewayInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListGatewayInstances(ListGatewayInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filterArn` ← `FilterArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListGatewayInstancesResponse`
- **Result**: `Task<ApiResult<ListGatewayInstancesResponse, ListGatewayInstancesError>> ListGatewayInstancesAsResult(ListGatewayInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGatewayInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGatewayInstancesRequest` | `src/AmazonMediaconnect/Requests/GatewayInstances/ListGatewayInstancesRequest.cs` |
| `ListGatewayInstancesResponse` | `src/AmazonMediaconnect/Models/ListGatewayInstancesResponse.cs` |
| `ListGatewayInstancesError` | `src/AmazonMediaconnect/Errors/ListGatewayInstancesError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateGatewayInstance

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGatewayInstance(UpdateGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayInstanceArn`
- **Returns**: `UpdateGatewayInstanceResponse`
- **Result**: `Task<ApiResult<UpdateGatewayInstanceResponse, UpdateGatewayInstanceError>> UpdateGatewayInstanceAsResult(UpdateGatewayInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGatewayInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGatewayInstanceRequest` | `src/AmazonMediaconnect/Requests/GatewayInstances/UpdateGatewayInstanceRequest.cs` |
| `V1GatewayInstancesRequest` | `src/AmazonMediaconnect/Models/V1GatewayInstancesRequest.cs` |
| `UpdateGatewayInstanceResponse` | `src/AmazonMediaconnect/Models/UpdateGatewayInstanceResponse.cs` |
| `UpdateGatewayInstanceError` | `src/AmazonMediaconnect/Errors/UpdateGatewayInstanceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

