<!-- Generated file — do not edit; regenerated with the SDK. -->

# Offerings — operations

Accessor: `client.Offerings` · Source: `src/AmazonMediaconnect/Api/Offerings.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeOffering

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOffering(DescribeOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OfferingArn`
- **Returns**: `DescribeOfferingResponse`
- **Result**: `Task<ApiResult<DescribeOfferingResponse, DescribeOfferingError>> DescribeOfferingAsResult(DescribeOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeOfferingError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOfferingRequest` | `src/AmazonMediaconnect/Requests/Offerings/DescribeOfferingRequest.cs` |
| `DescribeOfferingResponse` | `src/AmazonMediaconnect/Models/DescribeOfferingResponse.cs` |
| `DescribeOfferingError` | `src/AmazonMediaconnect/Errors/DescribeOfferingError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### ListOfferings

- **Auth**: `options.Sigv4`
- **Signature**: `ListOfferings(ListOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListOfferingsResponse`
- **Result**: `Task<ApiResult<ListOfferingsResponse, ListOfferingsError>> ListOfferingsAsResult(ListOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOfferingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOfferingsRequest` | `src/AmazonMediaconnect/Requests/Offerings/ListOfferingsRequest.cs` |
| `ListOfferingsResponse` | `src/AmazonMediaconnect/Models/ListOfferingsResponse.cs` |
| `ListOfferingsError` | `src/AmazonMediaconnect/Errors/ListOfferingsError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

### PurchaseOffering

- **Auth**: `options.Sigv4`
- **Signature**: `PurchaseOffering(PurchaseOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OfferingArn`
- **Returns**: `PurchaseOfferingResponse`
- **Result**: `Task<ApiResult<PurchaseOfferingResponse, PurchaseOfferingError>> PurchaseOfferingAsResult(PurchaseOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PurchaseOfferingError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PurchaseOfferingRequest` | `src/AmazonMediaconnect/Requests/Offerings/PurchaseOfferingRequest.cs` |
| `V1OfferingsRequest` | `src/AmazonMediaconnect/Models/V1OfferingsRequest.cs` |
| `PurchaseOfferingResponse` | `src/AmazonMediaconnect/Models/PurchaseOfferingResponse.cs` |
| `PurchaseOfferingError` | `src/AmazonMediaconnect/Errors/PurchaseOfferingError.cs` |
| `BadRequestException` | `src/AmazonMediaconnect/Models/BadRequestException.cs` |
| `ForbiddenException` | `src/AmazonMediaconnect/Models/ForbiddenException.cs` |
| `NotFoundException` | `src/AmazonMediaconnect/Models/NotFoundException.cs` |
| `TooManyRequestsException` | `src/AmazonMediaconnect/Models/TooManyRequestsException.cs` |
| `InternalServerErrorException` | `src/AmazonMediaconnect/Models/InternalServerErrorException.cs` |
| `ServiceUnavailableException` | `src/AmazonMediaconnect/Models/ServiceUnavailableException.cs` |

