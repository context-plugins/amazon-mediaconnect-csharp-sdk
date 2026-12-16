<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sources — operations

Accessor: `client.Sources` · Source: `src/AmazonMediaconnect/Api/Sources.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddBridgeSources2

- **Auth**: `options.Sigv4`
- **Signature**: `AddBridgeSources2(AddBridgeSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `AddBridgeSourcesResponse`
- **Result**: `Task<ApiResult<AddBridgeSourcesResponse, AddBridgeSources2Error>> AddBridgeSources2AsResult(AddBridgeSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddBridgeSources2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddBridgeSources2Request` | `src/AmazonMediaconnect/Requests/Sources/AddBridgeSources2Request.cs` |
| `V1BridgesSourcesRequest` | `src/AmazonMediaconnect/Models/V1BridgesSourcesRequest.cs` |
| `AddBridgeSourcesResponse` | `src/AmazonMediaconnect/Models/AddBridgeSourcesResponse.cs` |
| `AddBridgeSources2Error` | `src/AmazonMediaconnect/Errors/AddBridgeSources2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### AddFlowSources3

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowSources3(AddFlowSources3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowSourcesResponse`
- **Result**: `Task<ApiResult<AddFlowSourcesResponse, AddFlowSources3Error>> AddFlowSources3AsResult(AddFlowSources3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowSources3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowSources3Request` | `src/AmazonMediaconnect/Requests/Sources/AddFlowSources3Request.cs` |
| `V1FlowsSourceRequest` | `src/AmazonMediaconnect/Models/V1FlowsSourceRequest.cs` |
| `AddFlowSourcesResponse` | `src/AmazonMediaconnect/Models/AddFlowSourcesResponse.cs` |
| `AddFlowSources3Error` | `src/AmazonMediaconnect/Errors/AddFlowSources3Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveBridgeSource2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveBridgeSource2(RemoveBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `SourceName`
- **Returns**: `RemoveBridgeSourceResponse`
- **Result**: `Task<ApiResult<RemoveBridgeSourceResponse, RemoveBridgeSource2Error>> RemoveBridgeSource2AsResult(RemoveBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveBridgeSource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveBridgeSource2Request` | `src/AmazonMediaconnect/Requests/Sources/RemoveBridgeSource2Request.cs` |
| `RemoveBridgeSourceResponse` | `src/AmazonMediaconnect/Models/RemoveBridgeSourceResponse.cs` |
| `RemoveBridgeSource2Error` | `src/AmazonMediaconnect/Errors/RemoveBridgeSource2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowSource3

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowSource3(RemoveFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `SourceArn`
- **Returns**: `RemoveFlowSourceResponse`
- **Result**: `Task<ApiResult<RemoveFlowSourceResponse, RemoveFlowSource3Error>> RemoveFlowSource3AsResult(RemoveFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowSource3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowSource3Request` | `src/AmazonMediaconnect/Requests/Sources/RemoveFlowSource3Request.cs` |
| `RemoveFlowSourceResponse` | `src/AmazonMediaconnect/Models/RemoveFlowSourceResponse.cs` |
| `RemoveFlowSource3Error` | `src/AmazonMediaconnect/Errors/RemoveFlowSource3Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridgeSource2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridgeSource2(UpdateBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `SourceName`
- **Returns**: `UpdateBridgeSourceResponse`
- **Result**: `Task<ApiResult<UpdateBridgeSourceResponse, UpdateBridgeSource2Error>> UpdateBridgeSource2AsResult(UpdateBridgeSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBridgeSource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeSource2Request` | `src/AmazonMediaconnect/Requests/Sources/UpdateBridgeSource2Request.cs` |
| `V1BridgesSourcesRequestUpdateBridgeSource` | `src/AmazonMediaconnect/Models/V1BridgesSourcesRequestUpdateBridgeSource.cs` |
| `UpdateBridgeSourceResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeSourceResponse.cs` |
| `UpdateBridgeSource2Error` | `src/AmazonMediaconnect/Errors/UpdateBridgeSource2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowSource3

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowSource3(UpdateFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `SourceArn`
- **Returns**: `UpdateFlowSourceResponse`
- **Result**: `Task<ApiResult<UpdateFlowSourceResponse, UpdateFlowSource3Error>> UpdateFlowSource3AsResult(UpdateFlowSource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowSource3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowSource3Request` | `src/AmazonMediaconnect/Requests/Sources/UpdateFlowSource3Request.cs` |
| `V1FlowsSourceRequestUpdateFlowSource` | `src/AmazonMediaconnect/Models/V1FlowsSourceRequestUpdateFlowSource.cs` |
| `UpdateFlowSourceResponse` | `src/AmazonMediaconnect/Models/UpdateFlowSourceResponse.cs` |
| `UpdateFlowSource3Error` | `src/AmazonMediaconnect/Errors/UpdateFlowSource3Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

