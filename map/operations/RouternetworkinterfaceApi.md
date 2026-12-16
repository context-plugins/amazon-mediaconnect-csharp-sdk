<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouternetworkinterfaceApi — operations

Accessor: `client.RouternetworkinterfaceApi` · Source: `src/AmazonMediaconnect/Api/RouternetworkinterfaceApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetRouterNetworkInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRouterNetworkInterface2(BatchGetRouterNetworkInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arns`
- **Query params (wire ← C#)**: `arns` ← `Arns`
- **Returns**: `BatchGetRouterNetworkInterfaceResponse`
- **Result**: `Task<ApiResult<BatchGetRouterNetworkInterfaceResponse, BatchGetRouterNetworkInterface2Error>> BatchGetRouterNetworkInterface2AsResult(BatchGetRouterNetworkInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetRouterNetworkInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRouterNetworkInterface2Request` | `src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/BatchGetRouterNetworkInterface2Request.cs` |
| `BatchGetRouterNetworkInterfaceResponse` | `src/AmazonMediaconnect/Models/BatchGetRouterNetworkInterfaceResponse.cs` |
| `BatchGetRouterNetworkInterface2Error` | `src/AmazonMediaconnect/Errors/BatchGetRouterNetworkInterface2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### CreateRouterNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRouterNetworkInterface(CreateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRouterNetworkInterfaceResponse`
- **Result**: `Task<ApiResult<CreateRouterNetworkInterfaceResponse, CreateRouterNetworkInterfaceError>> CreateRouterNetworkInterfaceAsResult(CreateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRouterNetworkInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRouterNetworkInterfaceServiceQuotaExceededException([NotNullWhen(true)] out RouterNetworkInterfaceServiceQuotaExceededException? value)` [420] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRouterNetworkInterfaceRequest` | `src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/CreateRouterNetworkInterfaceRequest.cs` |
| `V1RouterNetworkInterfaceRequest` | `src/AmazonMediaconnect/Models/V1RouterNetworkInterfaceRequest.cs` |
| `CreateRouterNetworkInterfaceResponse` | `src/AmazonMediaconnect/Models/CreateRouterNetworkInterfaceResponse.cs` |
| `CreateRouterNetworkInterfaceError` | `src/AmazonMediaconnect/Errors/CreateRouterNetworkInterfaceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `RouterNetworkInterfaceServiceQuotaExceededException` | `src/AmazonMediaconnect/Models/RouterNetworkInterfaceServiceQuotaExceededException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### DeleteRouterNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRouterNetworkInterface(DeleteRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DeleteRouterNetworkInterfaceResponse`
- **Result**: `Task<ApiResult<DeleteRouterNetworkInterfaceResponse, DeleteRouterNetworkInterfaceError>> DeleteRouterNetworkInterfaceAsResult(DeleteRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRouterNetworkInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRouterNetworkInterfaceRequest` | `src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/DeleteRouterNetworkInterfaceRequest.cs` |
| `DeleteRouterNetworkInterfaceResponse` | `src/AmazonMediaconnect/Models/DeleteRouterNetworkInterfaceResponse.cs` |
| `DeleteRouterNetworkInterfaceError` | `src/AmazonMediaconnect/Errors/DeleteRouterNetworkInterfaceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### GetRouterNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `GetRouterNetworkInterface(GetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetRouterNetworkInterfaceResponse`
- **Result**: `Task<ApiResult<GetRouterNetworkInterfaceResponse, GetRouterNetworkInterfaceError>> GetRouterNetworkInterfaceAsResult(GetRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRouterNetworkInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRouterNetworkInterfaceRequest` | `src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/GetRouterNetworkInterfaceRequest.cs` |
| `GetRouterNetworkInterfaceResponse` | `src/AmazonMediaconnect/Models/GetRouterNetworkInterfaceResponse.cs` |
| `GetRouterNetworkInterfaceError` | `src/AmazonMediaconnect/Errors/GetRouterNetworkInterfaceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListRouterNetworkInterfaces2

- **Auth**: `options.Sigv4`
- **Signature**: `ListRouterNetworkInterfaces2(ListRouterNetworkInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRouterNetworkInterfacesResponse`
- **Result**: `Task<ApiResult<ListRouterNetworkInterfacesResponse, ListRouterNetworkInterfaces2Error>> ListRouterNetworkInterfaces2AsResult(ListRouterNetworkInterfaces2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRouterNetworkInterfaces2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRouterNetworkInterfaces2Request` | `src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/ListRouterNetworkInterfaces2Request.cs` |
| `V1RouterNetworkInterfacesRequest` | `src/AmazonMediaconnect/Models/V1RouterNetworkInterfacesRequest.cs` |
| `ListRouterNetworkInterfacesResponse` | `src/AmazonMediaconnect/Models/ListRouterNetworkInterfacesResponse.cs` |
| `ListRouterNetworkInterfaces2Error` | `src/AmazonMediaconnect/Errors/ListRouterNetworkInterfaces2Error.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### UpdateRouterNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRouterNetworkInterface(UpdateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `UpdateRouterNetworkInterfaceResponse`
- **Result**: `Task<ApiResult<UpdateRouterNetworkInterfaceResponse, UpdateRouterNetworkInterfaceError>> UpdateRouterNetworkInterfaceAsResult(UpdateRouterNetworkInterfaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRouterNetworkInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRouterNetworkInterfaceRequest` | `src/AmazonMediaconnect/Requests/RouternetworkinterfaceApi/UpdateRouterNetworkInterfaceRequest.cs` |
| `V1RouterNetworkInterfaceRequestUpdateRouterNetworkInterface` | `src/AmazonMediaconnect/Models/V1RouterNetworkInterfaceRequestUpdateRouterNetworkInterface.cs` |
| `UpdateRouterNetworkInterfaceResponse` | `src/AmazonMediaconnect/Models/UpdateRouterNetworkInterfaceResponse.cs` |
| `UpdateRouterNetworkInterfaceError` | `src/AmazonMediaconnect/Errors/UpdateRouterNetworkInterfaceError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `ConflictException` | `src/AmazonMediaconnect/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

