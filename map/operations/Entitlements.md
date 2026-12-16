<!-- Generated file — do not edit; regenerated with the SDK. -->

# Entitlements — operations

Accessor: `client.Entitlements` · Source: `src/AmazonMediaconnect/Api/Entitlements.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GrantFlowEntitlements

- **Auth**: `options.Sigv4`
- **Signature**: `GrantFlowEntitlements(GrantFlowEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `GrantFlowEntitlementsResponse`
- **Result**: `Task<ApiResult<GrantFlowEntitlementsResponse, GrantFlowEntitlementsError>> GrantFlowEntitlementsAsResult(GrantFlowEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GrantFlowEntitlementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetGrantFlowEntitlements420Exception([NotNullWhen(true)] out GrantFlowEntitlements420Exception? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GrantFlowEntitlementsRequest` | `src/AmazonMediaconnect/Requests/Entitlements/GrantFlowEntitlementsRequest.cs` |
| `V1FlowsEntitlementsRequest` | `src/AmazonMediaconnect/Models/V1FlowsEntitlementsRequest.cs` |
| `GrantFlowEntitlementsResponse` | `src/AmazonMediaconnect/Models/GrantFlowEntitlementsResponse.cs` |
| `GrantFlowEntitlementsError` | `src/AmazonMediaconnect/Errors/GrantFlowEntitlementsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `GrantFlowEntitlements420Exception` | `src/AmazonMediaconnect/Models/GrantFlowEntitlements420Exception.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListEntitlements

- **Auth**: `options.Sigv4`
- **Signature**: `ListEntitlements(ListEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEntitlementsResponse`
- **Result**: `Task<ApiResult<ListEntitlementsResponse, ListEntitlementsError>> ListEntitlementsAsResult(ListEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEntitlementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEntitlementsRequest` | `src/AmazonMediaconnect/Requests/Entitlements/ListEntitlementsRequest.cs` |
| `ListEntitlementsResponse` | `src/AmazonMediaconnect/Models/ListEntitlementsResponse.cs` |
| `ListEntitlementsError` | `src/AmazonMediaconnect/Errors/ListEntitlementsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RevokeFlowEntitlement

- **Auth**: `options.Sigv4`
- **Signature**: `RevokeFlowEntitlement(RevokeFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntitlementArn`, `FlowArn`
- **Returns**: `RevokeFlowEntitlementResponse`
- **Result**: `Task<ApiResult<RevokeFlowEntitlementResponse, RevokeFlowEntitlementError>> RevokeFlowEntitlementAsResult(RevokeFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeFlowEntitlementError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeFlowEntitlementRequest` | `src/AmazonMediaconnect/Requests/Entitlements/RevokeFlowEntitlementRequest.cs` |
| `RevokeFlowEntitlementResponse` | `src/AmazonMediaconnect/Models/RevokeFlowEntitlementResponse.cs` |
| `RevokeFlowEntitlementError` | `src/AmazonMediaconnect/Errors/RevokeFlowEntitlementError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowEntitlement

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowEntitlement(UpdateFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntitlementArn`, `FlowArn`
- **Returns**: `UpdateFlowEntitlementResponse`
- **Result**: `Task<ApiResult<UpdateFlowEntitlementResponse, UpdateFlowEntitlementError>> UpdateFlowEntitlementAsResult(UpdateFlowEntitlementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowEntitlementError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowEntitlementRequest` | `src/AmazonMediaconnect/Requests/Entitlements/UpdateFlowEntitlementRequest.cs` |
| `V1FlowsEntitlementsRequestUpdateFlowEntitlement` | `src/AmazonMediaconnect/Models/V1FlowsEntitlementsRequestUpdateFlowEntitlement.cs` |
| `UpdateFlowEntitlementResponse` | `src/AmazonMediaconnect/Models/UpdateFlowEntitlementResponse.cs` |
| `UpdateFlowEntitlementError` | `src/AmazonMediaconnect/Errors/UpdateFlowEntitlementError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

