<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouteroutputApi — operations

Accessor: `client.RouteroutputApi` · Source: `src/AmazonMediaconnect/Api/RouteroutputApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetRouterOutput2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRouterOutput2(BatchGetRouterOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetRouterOutputResponse`
- **Result**: `Task<ApiResult<BatchGetRouterOutputResponse, BatchGetRouterOutput2Error>> BatchGetRouterOutput2AsResult(BatchGetRouterOutput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetRouterOutput2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRouterOutput2Request` | `src/AmazonMediaconnect/Requests/RouteroutputApi/BatchGetRouterOutput2Request.cs` |
| `BatchGetRouterOutputResponse` | `src/AmazonMediaconnect/Models/BatchGetRouterOutputResponse.cs` |
| `BatchGetRouterOutput2Error` | `src/AmazonMediaconnect/Errors/BatchGetRouterOutput2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### CreateRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRouterOutput(CreateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRouterOutputResponse`
- **Result**: `Task<ApiResult<CreateRouterOutputResponse, CreateRouterOutputError>> CreateRouterOutputAsResult(CreateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRouterOutputServiceQuotaExceededException([NotNullWhen(true)] out RouterOutputServiceQuotaExceededException? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/CreateRouterOutputRequest.cs` |
| `V1RouterOutputRequest` | `src/AmazonMediaconnect/Models/V1RouterOutputRequest.cs` |
| `CreateRouterOutputResponse` | `src/AmazonMediaconnect/Models/CreateRouterOutputResponse.cs` |
| `CreateRouterOutputError` | `src/AmazonMediaconnect/Errors/CreateRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `RouterOutputServiceQuotaExceededException` | `src/AmazonMediaconnect/Models/RouterOutputServiceQuotaExceededException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DeleteRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRouterOutput(DeleteRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DeleteRouterOutputResponse`
- **Result**: `Task<ApiResult<DeleteRouterOutputResponse, DeleteRouterOutputError>> DeleteRouterOutputAsResult(DeleteRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/DeleteRouterOutputRequest.cs` |
| `DeleteRouterOutputResponse` | `src/AmazonMediaconnect/Models/DeleteRouterOutputResponse.cs` |
| `DeleteRouterOutputError` | `src/AmazonMediaconnect/Errors/DeleteRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GetRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `GetRouterOutput(GetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetRouterOutputResponse`
- **Result**: `Task<ApiResult<GetRouterOutputResponse, GetRouterOutputError>> GetRouterOutputAsResult(GetRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/GetRouterOutputRequest.cs` |
| `GetRouterOutputResponse` | `src/AmazonMediaconnect/Models/GetRouterOutputResponse.cs` |
| `GetRouterOutputError` | `src/AmazonMediaconnect/Errors/GetRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListRouterOutputs2

- **Auth**: `options.Sigv4`
- **Signature**: `ListRouterOutputs2(ListRouterOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRouterOutputsResponse`
- **Result**: `Task<ApiResult<ListRouterOutputsResponse, ListRouterOutputs2Error>> ListRouterOutputs2AsResult(ListRouterOutputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRouterOutputs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRouterOutputs2Request` | `src/AmazonMediaconnect/Requests/RouteroutputApi/ListRouterOutputs2Request.cs` |
| `V1RouterOutputsRequest` | `src/AmazonMediaconnect/Models/V1RouterOutputsRequest.cs` |
| `ListRouterOutputsResponse` | `src/AmazonMediaconnect/Models/ListRouterOutputsResponse.cs` |
| `ListRouterOutputs2Error` | `src/AmazonMediaconnect/Errors/ListRouterOutputs2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### RestartRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `RestartRouterOutput(RestartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `RestartRouterOutputResponse`
- **Result**: `Task<ApiResult<RestartRouterOutputResponse, RestartRouterOutputError>> RestartRouterOutputAsResult(RestartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestartRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestartRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/RestartRouterOutputRequest.cs` |
| `RestartRouterOutputResponse` | `src/AmazonMediaconnect/Models/RestartRouterOutputResponse.cs` |
| `RestartRouterOutputError` | `src/AmazonMediaconnect/Errors/RestartRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### StartRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `StartRouterOutput(StartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `StartRouterOutputResponse`
- **Result**: `Task<ApiResult<StartRouterOutputResponse, StartRouterOutputError>> StartRouterOutputAsResult(StartRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/StartRouterOutputRequest.cs` |
| `StartRouterOutputResponse` | `src/AmazonMediaconnect/Models/StartRouterOutputResponse.cs` |
| `StartRouterOutputError` | `src/AmazonMediaconnect/Errors/StartRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### StopRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `StopRouterOutput(StopRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `StopRouterOutputResponse`
- **Result**: `Task<ApiResult<StopRouterOutputResponse, StopRouterOutputError>> StopRouterOutputAsResult(StopRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/StopRouterOutputRequest.cs` |
| `StopRouterOutputResponse` | `src/AmazonMediaconnect/Models/StopRouterOutputResponse.cs` |
| `StopRouterOutputError` | `src/AmazonMediaconnect/Errors/StopRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### TakeRouterInput

- **Auth**: `options.Sigv4`
- **Signature**: `TakeRouterInput(TakeRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RouterOutputArn`
- **Returns**: `TakeRouterInputResponse`
- **Result**: `Task<ApiResult<TakeRouterInputResponse, TakeRouterInputError>> TakeRouterInputAsResult(TakeRouterInputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TakeRouterInputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TakeRouterInputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/TakeRouterInputRequest.cs` |
| `V1RouterOutputTakeRouterInputRequest` | `src/AmazonMediaconnect/Models/V1RouterOutputTakeRouterInputRequest.cs` |
| `TakeRouterInputResponse` | `src/AmazonMediaconnect/Models/TakeRouterInputResponse.cs` |
| `TakeRouterInputError` | `src/AmazonMediaconnect/Errors/TakeRouterInputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateRouterOutput

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRouterOutput(UpdateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `UpdateRouterOutputResponse`
- **Result**: `Task<ApiResult<UpdateRouterOutputResponse, UpdateRouterOutputError>> UpdateRouterOutputAsResult(UpdateRouterOutputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRouterOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRouterOutputRequest` | `src/AmazonMediaconnect/Requests/RouteroutputApi/UpdateRouterOutputRequest.cs` |
| `V1RouterOutputRequestUpdateRouterOutput` | `src/AmazonMediaconnect/Models/V1RouterOutputRequestUpdateRouterOutput.cs` |
| `UpdateRouterOutputResponse` | `src/AmazonMediaconnect/Models/UpdateRouterOutputResponse.cs` |
| `UpdateRouterOutputError` | `src/AmazonMediaconnect/Errors/UpdateRouterOutputError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

