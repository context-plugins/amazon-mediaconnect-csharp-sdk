<!-- Generated file — do not edit; regenerated with the SDK. -->

# Reservations — operations

Accessor: `client.Reservations` · Source: `src/AmazonMediaconnect/Api/Reservations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeReservation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservation(DescribeReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReservationArn`
- **Returns**: `DescribeReservationResponse`
- **Result**: `Task<ApiResult<DescribeReservationResponse, DescribeReservationError>> DescribeReservationAsResult(DescribeReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservationRequest` | `src/AmazonMediaconnect/Requests/Reservations/DescribeReservationRequest.cs` |
| `DescribeReservationResponse` | `src/AmazonMediaconnect/Models/DescribeReservationResponse.cs` |
| `DescribeReservationError` | `src/AmazonMediaconnect/Errors/DescribeReservationError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListReservations

- **Auth**: `options.Sigv4`
- **Signature**: `ListReservations(ListReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListReservationsResponse`
- **Result**: `Task<ApiResult<ListReservationsResponse, ListReservationsError>> ListReservationsAsResult(ListReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReservationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReservationsRequest` | `src/AmazonMediaconnect/Requests/Reservations/ListReservationsRequest.cs` |
| `ListReservationsResponse` | `src/AmazonMediaconnect/Models/ListReservationsResponse.cs` |
| `ListReservationsError` | `src/AmazonMediaconnect/Errors/ListReservationsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

