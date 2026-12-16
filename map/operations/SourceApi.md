<!-- Generated file — do not edit; regenerated with the SDK. -->

# SourceApi — operations

Accessor: `client.SourceApi` · Source: `src/AmazonMediaconnect/Api/SourceApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddFlowSources2

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowSources2(AddFlowSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowSourcesResponse`
- **Result**: `Task<ApiResult<AddFlowSourcesResponse, AddFlowSources2Error>> AddFlowSources2AsResult(AddFlowSources2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowSources2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowSources2Request` | `src/AmazonMediaconnect/Requests/SourceApi/AddFlowSources2Request.cs` |
| `V1FlowsSourceRequest` | `src/AmazonMediaconnect/Models/V1FlowsSourceRequest.cs` |
| `AddFlowSourcesResponse` | `src/AmazonMediaconnect/Models/AddFlowSourcesResponse.cs` |
| `AddFlowSources2Error` | `src/AmazonMediaconnect/Errors/AddFlowSources2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowSource2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowSource2(RemoveFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `SourceArn`
- **Returns**: `RemoveFlowSourceResponse`
- **Result**: `Task<ApiResult<RemoveFlowSourceResponse, RemoveFlowSource2Error>> RemoveFlowSource2AsResult(RemoveFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowSource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowSource2Request` | `src/AmazonMediaconnect/Requests/SourceApi/RemoveFlowSource2Request.cs` |
| `RemoveFlowSourceResponse` | `src/AmazonMediaconnect/Models/RemoveFlowSourceResponse.cs` |
| `RemoveFlowSource2Error` | `src/AmazonMediaconnect/Errors/RemoveFlowSource2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowSource2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowSource2(UpdateFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `SourceArn`
- **Returns**: `UpdateFlowSourceResponse`
- **Result**: `Task<ApiResult<UpdateFlowSourceResponse, UpdateFlowSource2Error>> UpdateFlowSource2AsResult(UpdateFlowSource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowSource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowSource2Request` | `src/AmazonMediaconnect/Requests/SourceApi/UpdateFlowSource2Request.cs` |
| `V1FlowsSourceRequestUpdateFlowSource` | `src/AmazonMediaconnect/Models/V1FlowsSourceRequestUpdateFlowSource.cs` |
| `UpdateFlowSourceResponse` | `src/AmazonMediaconnect/Models/UpdateFlowSourceResponse.cs` |
| `UpdateFlowSource2Error` | `src/AmazonMediaconnect/Errors/UpdateFlowSource2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

