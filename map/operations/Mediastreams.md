<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mediastreams — operations

Accessor: `client.Mediastreams` · Source: `src/AmazonMediaconnect/Api/Mediastreams.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddFlowMediaStreams2

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowMediaStreams2(AddFlowMediaStreams2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowMediaStreamsResponse`
- **Result**: `Task<ApiResult<AddFlowMediaStreamsResponse, AddFlowMediaStreams2Error>> AddFlowMediaStreams2AsResult(AddFlowMediaStreams2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowMediaStreams2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowMediaStreams2Request` | `src/AmazonMediaconnect/Requests/Mediastreams/AddFlowMediaStreams2Request.cs` |
| `V1FlowsMediaStreamsRequest` | `src/AmazonMediaconnect/Models/V1FlowsMediaStreamsRequest.cs` |
| `AddFlowMediaStreamsResponse` | `src/AmazonMediaconnect/Models/AddFlowMediaStreamsResponse.cs` |
| `AddFlowMediaStreams2Error` | `src/AmazonMediaconnect/Errors/AddFlowMediaStreams2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowMediaStream2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowMediaStream2(RemoveFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `MediaStreamName`
- **Returns**: `RemoveFlowMediaStreamResponse`
- **Result**: `Task<ApiResult<RemoveFlowMediaStreamResponse, RemoveFlowMediaStream2Error>> RemoveFlowMediaStream2AsResult(RemoveFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowMediaStream2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowMediaStream2Request` | `src/AmazonMediaconnect/Requests/Mediastreams/RemoveFlowMediaStream2Request.cs` |
| `RemoveFlowMediaStreamResponse` | `src/AmazonMediaconnect/Models/RemoveFlowMediaStreamResponse.cs` |
| `RemoveFlowMediaStream2Error` | `src/AmazonMediaconnect/Errors/RemoveFlowMediaStream2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowMediaStream2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowMediaStream2(UpdateFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `MediaStreamName`
- **Returns**: `UpdateFlowMediaStreamResponse`
- **Result**: `Task<ApiResult<UpdateFlowMediaStreamResponse, UpdateFlowMediaStream2Error>> UpdateFlowMediaStream2AsResult(UpdateFlowMediaStream2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowMediaStream2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowMediaStream2Request` | `src/AmazonMediaconnect/Requests/Mediastreams/UpdateFlowMediaStream2Request.cs` |
| `V1FlowsMediaStreamsRequestUpdateFlowMediaStream` | `src/AmazonMediaconnect/Models/V1FlowsMediaStreamsRequestUpdateFlowMediaStream.cs` |
| `UpdateFlowMediaStreamResponse` | `src/AmazonMediaconnect/Models/UpdateFlowMediaStreamResponse.cs` |
| `UpdateFlowMediaStream2Error` | `src/AmazonMediaconnect/Errors/UpdateFlowMediaStream2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

