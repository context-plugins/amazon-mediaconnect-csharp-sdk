<!-- Generated file — do not edit; regenerated with the SDK. -->

# Outputs — operations

Accessor: `client.Outputs` · Source: `src/AmazonMediaconnect/Api/Outputs.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddBridgeOutputs2

- **Auth**: `options.Sigv4`
- **Signature**: `AddBridgeOutputs2(AddBridgeOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `AddBridgeOutputsResponse`
- **Result**: `Task<ApiResult<AddBridgeOutputsResponse, AddBridgeOutputs2Error>> AddBridgeOutputs2AsResult(AddBridgeOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddBridgeOutputs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddBridgeOutputs2Request` | `src/AmazonMediaconnect/Requests/Outputs/AddBridgeOutputs2Request.cs` |
| `V1BridgesOutputsRequest` | `src/AmazonMediaconnect/Models/V1BridgesOutputsRequest.cs` |
| `AddBridgeOutputsResponse` | `src/AmazonMediaconnect/Models/AddBridgeOutputsResponse.cs` |
| `AddBridgeOutputs2Error` | `src/AmazonMediaconnect/Errors/AddBridgeOutputs2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### AddFlowOutputs2

- **Auth**: `options.Sigv4`
- **Signature**: `AddFlowOutputs2(AddFlowOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`
- **Returns**: `AddFlowOutputsResponse`
- **Result**: `Task<ApiResult<AddFlowOutputsResponse, AddFlowOutputs2Error>> AddFlowOutputs2AsResult(AddFlowOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddFlowOutputs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetAddFlowOutputs420Exception([NotNullWhen(true)] out AddFlowOutputs420Exception? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddFlowOutputs2Request` | `src/AmazonMediaconnect/Requests/Outputs/AddFlowOutputs2Request.cs` |
| `V1FlowsOutputsRequest` | `src/AmazonMediaconnect/Models/V1FlowsOutputsRequest.cs` |
| `AddFlowOutputsResponse` | `src/AmazonMediaconnect/Models/AddFlowOutputsResponse.cs` |
| `AddFlowOutputs2Error` | `src/AmazonMediaconnect/Errors/AddFlowOutputs2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `AddFlowOutputs420Exception` | `src/AmazonMediaconnect/Models/AddFlowOutputs420Exception.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveBridgeOutput2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveBridgeOutput2(RemoveBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `OutputName`
- **Returns**: `RemoveBridgeOutputResponse`
- **Result**: `Task<ApiResult<RemoveBridgeOutputResponse, RemoveBridgeOutput2Error>> RemoveBridgeOutput2AsResult(RemoveBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveBridgeOutput2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveBridgeOutput2Request` | `src/AmazonMediaconnect/Requests/Outputs/RemoveBridgeOutput2Request.cs` |
| `RemoveBridgeOutputResponse` | `src/AmazonMediaconnect/Models/RemoveBridgeOutputResponse.cs` |
| `RemoveBridgeOutput2Error` | `src/AmazonMediaconnect/Errors/RemoveBridgeOutput2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveFlowOutput2

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFlowOutput2(RemoveFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `OutputArn`
- **Returns**: `RemoveFlowOutputResponse`
- **Result**: `Task<ApiResult<RemoveFlowOutputResponse, RemoveFlowOutput2Error>> RemoveFlowOutput2AsResult(RemoveFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFlowOutput2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFlowOutput2Request` | `src/AmazonMediaconnect/Requests/Outputs/RemoveFlowOutput2Request.cs` |
| `RemoveFlowOutputResponse` | `src/AmazonMediaconnect/Models/RemoveFlowOutputResponse.cs` |
| `RemoveFlowOutput2Error` | `src/AmazonMediaconnect/Errors/RemoveFlowOutput2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridgeOutput2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridgeOutput2(UpdateBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `OutputName`
- **Returns**: `UpdateBridgeOutputResponse`
- **Result**: `Task<ApiResult<UpdateBridgeOutputResponse, UpdateBridgeOutput2Error>> UpdateBridgeOutput2AsResult(UpdateBridgeOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBridgeOutput2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeOutput2Request` | `src/AmazonMediaconnect/Requests/Outputs/UpdateBridgeOutput2Request.cs` |
| `V1BridgesOutputsRequestUpdateBridgeOutput` | `src/AmazonMediaconnect/Models/V1BridgesOutputsRequestUpdateBridgeOutput.cs` |
| `UpdateBridgeOutputResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeOutputResponse.cs` |
| `UpdateBridgeOutput2Error` | `src/AmazonMediaconnect/Errors/UpdateBridgeOutput2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateFlowOutput2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlowOutput2(UpdateFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowArn`, `OutputArn`
- **Returns**: `UpdateFlowOutputResponse`
- **Result**: `Task<ApiResult<UpdateFlowOutputResponse, UpdateFlowOutput2Error>> UpdateFlowOutput2AsResult(UpdateFlowOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowOutput2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowOutput2Request` | `src/AmazonMediaconnect/Requests/Outputs/UpdateFlowOutput2Request.cs` |
| `V1FlowsOutputsRequestUpdateFlowOutput` | `src/AmazonMediaconnect/Models/V1FlowsOutputsRequestUpdateFlowOutput.cs` |
| `UpdateFlowOutputResponse` | `src/AmazonMediaconnect/Models/UpdateFlowOutputResponse.cs` |
| `UpdateFlowOutput2Error` | `src/AmazonMediaconnect/Errors/UpdateFlowOutput2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

