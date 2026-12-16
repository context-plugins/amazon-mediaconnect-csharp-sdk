<!-- Generated file — do not edit; regenerated with the SDK. -->

# Bridges — operations

Accessor: `client.Bridges` · Source: `src/AmazonMediaconnect/Api/Bridges.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddBridgeOutputs

- **Auth**: `options.Sigv4`
- **Signature**: `AddBridgeOutputs(AddBridgeOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `AddBridgeOutputsResponse`
- **Result**: `Task<ApiResult<AddBridgeOutputsResponse, AddBridgeOutputsError>> AddBridgeOutputsAsResult(AddBridgeOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddBridgeOutputsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddBridgeOutputsRequest` | `src/AmazonMediaconnect/Requests/Bridges/AddBridgeOutputsRequest.cs` |
| `V1BridgesOutputsRequest` | `src/AmazonMediaconnect/Models/V1BridgesOutputsRequest.cs` |
| `AddBridgeOutputsResponse` | `src/AmazonMediaconnect/Models/AddBridgeOutputsResponse.cs` |
| `AddBridgeOutputsError` | `src/AmazonMediaconnect/Errors/AddBridgeOutputsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### AddBridgeSources

- **Auth**: `options.Sigv4`
- **Signature**: `AddBridgeSources(AddBridgeSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `AddBridgeSourcesResponse`
- **Result**: `Task<ApiResult<AddBridgeSourcesResponse, AddBridgeSourcesError>> AddBridgeSourcesAsResult(AddBridgeSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddBridgeSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddBridgeSourcesRequest` | `src/AmazonMediaconnect/Requests/Bridges/AddBridgeSourcesRequest.cs` |
| `V1BridgesSourcesRequest` | `src/AmazonMediaconnect/Models/V1BridgesSourcesRequest.cs` |
| `AddBridgeSourcesResponse` | `src/AmazonMediaconnect/Models/AddBridgeSourcesResponse.cs` |
| `AddBridgeSourcesError` | `src/AmazonMediaconnect/Errors/AddBridgeSourcesError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### CreateBridge

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBridge(CreateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateBridgeResponse`
- **Result**: `Task<ApiResult<CreateBridgeResponse, CreateBridgeError>> CreateBridgeAsResult(CreateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBridgeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetCreateBridge420Exception([NotNullWhen(true)] out CreateBridge420Exception? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBridgeRequest` | `src/AmazonMediaconnect/Requests/Bridges/CreateBridgeRequest.cs` |
| `V1BridgesRequest` | `src/AmazonMediaconnect/Models/V1BridgesRequest.cs` |
| `CreateBridgeResponse` | `src/AmazonMediaconnect/Models/CreateBridgeResponse.cs` |
| `CreateBridgeError` | `src/AmazonMediaconnect/Errors/CreateBridgeError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `CreateBridge420Exception` | `src/AmazonMediaconnect/Models/CreateBridge420Exception.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DeleteBridge

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBridge(DeleteBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `DeleteBridgeResponse`
- **Result**: `Task<ApiResult<DeleteBridgeResponse, DeleteBridgeError>> DeleteBridgeAsResult(DeleteBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBridgeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBridgeRequest` | `src/AmazonMediaconnect/Requests/Bridges/DeleteBridgeRequest.cs` |
| `DeleteBridgeResponse` | `src/AmazonMediaconnect/Models/DeleteBridgeResponse.cs` |
| `DeleteBridgeError` | `src/AmazonMediaconnect/Errors/DeleteBridgeError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DescribeBridge

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBridge(DescribeBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `DescribeBridgeResponse`
- **Result**: `Task<ApiResult<DescribeBridgeResponse, DescribeBridgeError>> DescribeBridgeAsResult(DescribeBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeBridgeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBridgeRequest` | `src/AmazonMediaconnect/Requests/Bridges/DescribeBridgeRequest.cs` |
| `DescribeBridgeResponse` | `src/AmazonMediaconnect/Models/DescribeBridgeResponse.cs` |
| `DescribeBridgeError` | `src/AmazonMediaconnect/Errors/DescribeBridgeError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListBridges

- **Auth**: `options.Sigv4`
- **Signature**: `ListBridges(ListBridgesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filterArn` ← `FilterArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListBridgesResponse`
- **Result**: `Task<ApiResult<ListBridgesResponse, ListBridgesError>> ListBridgesAsResult(ListBridgesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBridgesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBridgesRequest` | `src/AmazonMediaconnect/Requests/Bridges/ListBridgesRequest.cs` |
| `ListBridgesResponse` | `src/AmazonMediaconnect/Models/ListBridgesResponse.cs` |
| `ListBridgesError` | `src/AmazonMediaconnect/Errors/ListBridgesError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveBridgeOutput

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveBridgeOutput(RemoveBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `OutputName`
- **Returns**: `RemoveBridgeOutputResponse`
- **Result**: `Task<ApiResult<RemoveBridgeOutputResponse, RemoveBridgeOutputError>> RemoveBridgeOutputAsResult(RemoveBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveBridgeOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveBridgeOutputRequest` | `src/AmazonMediaconnect/Requests/Bridges/RemoveBridgeOutputRequest.cs` |
| `RemoveBridgeOutputResponse` | `src/AmazonMediaconnect/Models/RemoveBridgeOutputResponse.cs` |
| `RemoveBridgeOutputError` | `src/AmazonMediaconnect/Errors/RemoveBridgeOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RemoveBridgeSource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveBridgeSource(RemoveBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `SourceName`
- **Returns**: `RemoveBridgeSourceResponse`
- **Result**: `Task<ApiResult<RemoveBridgeSourceResponse, RemoveBridgeSourceError>> RemoveBridgeSourceAsResult(RemoveBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveBridgeSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveBridgeSourceRequest` | `src/AmazonMediaconnect/Requests/Bridges/RemoveBridgeSourceRequest.cs` |
| `RemoveBridgeSourceResponse` | `src/AmazonMediaconnect/Models/RemoveBridgeSourceResponse.cs` |
| `RemoveBridgeSourceError` | `src/AmazonMediaconnect/Errors/RemoveBridgeSourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridge

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridge(UpdateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `UpdateBridgeResponse`
- **Result**: `Task<ApiResult<UpdateBridgeResponse, UpdateBridgeError>> UpdateBridgeAsResult(UpdateBridgeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBridgeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeRequest` | `src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeRequest.cs` |
| `V1BridgesRequestUpdateBridge` | `src/AmazonMediaconnect/Models/V1BridgesRequestUpdateBridge.cs` |
| `UpdateBridgeResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeResponse.cs` |
| `UpdateBridgeError` | `src/AmazonMediaconnect/Errors/UpdateBridgeError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridgeOutput

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridgeOutput(UpdateBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `OutputName`
- **Returns**: `UpdateBridgeOutputResponse`
- **Result**: `Task<ApiResult<UpdateBridgeOutputResponse, UpdateBridgeOutputError>> UpdateBridgeOutputAsResult(UpdateBridgeOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBridgeOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeOutputRequest` | `src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeOutputRequest.cs` |
| `V1BridgesOutputsRequestUpdateBridgeOutput` | `src/AmazonMediaconnect/Models/V1BridgesOutputsRequestUpdateBridgeOutput.cs` |
| `UpdateBridgeOutputResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeOutputResponse.cs` |
| `UpdateBridgeOutputError` | `src/AmazonMediaconnect/Errors/UpdateBridgeOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridgeSource

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridgeSource(UpdateBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`, `SourceName`
- **Returns**: `UpdateBridgeSourceResponse`
- **Result**: `Task<ApiResult<UpdateBridgeSourceResponse, UpdateBridgeSourceError>> UpdateBridgeSourceAsResult(UpdateBridgeSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBridgeSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeSourceRequest` | `src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeSourceRequest.cs` |
| `V1BridgesSourcesRequestUpdateBridgeSource` | `src/AmazonMediaconnect/Models/V1BridgesSourcesRequestUpdateBridgeSource.cs` |
| `UpdateBridgeSourceResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeSourceResponse.cs` |
| `UpdateBridgeSourceError` | `src/AmazonMediaconnect/Errors/UpdateBridgeSourceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateBridgeState

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateBridgeState(UpdateBridgeStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BridgeArn`
- **Returns**: `UpdateBridgeStateResponse`
- **Result**: `Task<ApiResult<UpdateBridgeStateResponse, UpdateBridgeStateError>> UpdateBridgeStateAsResult(UpdateBridgeStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBridgeStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBridgeStateRequest` | `src/AmazonMediaconnect/Requests/Bridges/UpdateBridgeStateRequest.cs` |
| `V1BridgesStateRequest` | `src/AmazonMediaconnect/Models/V1BridgesStateRequest.cs` |
| `UpdateBridgeStateResponse` | `src/AmazonMediaconnect/Models/UpdateBridgeStateResponse.cs` |
| `UpdateBridgeStateError` | `src/AmazonMediaconnect/Errors/UpdateBridgeStateError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

