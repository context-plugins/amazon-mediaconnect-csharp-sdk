using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMediaconnect.Core.ErrorResponse;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Errors;

public sealed class GrantFlowEntitlements2Error : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<ForbiddenException> _forbiddenExceptionValue;

    private readonly Optional<GrantFlowEntitlements420Exception> _grantFlowEntitlements420ExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<NotFoundException> _notFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private GrantFlowEntitlements2Error(Optional<BadRequestException> badRequestExceptionValue,
        Optional<ForbiddenException> forbiddenExceptionValue,
        Optional<GrantFlowEntitlements420Exception> grantFlowEntitlements420ExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<NotFoundException> notFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _forbiddenExceptionValue = forbiddenExceptionValue;
        _grantFlowEntitlements420ExceptionValue = grantFlowEntitlements420ExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _notFoundExceptionValue = notFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static GrantFlowEntitlements2Error AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default, default, default, default, default);

    private static GrantFlowEntitlements2Error AsForbiddenException(ForbiddenException value) =>
        new(default, Optional<ForbiddenException>.Some(value), default, default, default, default, default, default);

    private static GrantFlowEntitlements2Error AsGrantFlowEntitlements420Exception(GrantFlowEntitlements420Exception value) =>
        new(
            default,
            default,
            Optional<GrantFlowEntitlements420Exception>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static GrantFlowEntitlements2Error AsInternalServerErrorException(InternalServerErrorException value) =>
        new(
            default,
            default,
            default,
            Optional<InternalServerErrorException>.Some(value),
            default,
            default,
            default,
            default);

    private static GrantFlowEntitlements2Error AsNotFoundException(NotFoundException value) =>
        new(default, default, default, default, Optional<NotFoundException>.Some(value), default, default, default);

    private static GrantFlowEntitlements2Error AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default);

    private static GrantFlowEntitlements2Error AsTooManyRequestsException(TooManyRequestsException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<TooManyRequestsException>.Some(value),
            default);

    private static GrantFlowEntitlements2Error AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value) =>
        _forbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetGrantFlowEntitlements420Exception([NotNullWhen(true)] out GrantFlowEntitlements420Exception? value) =>
        _grantFlowEntitlements420ExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value) =>
        _notFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<ForbiddenException, TResult> onForbiddenException,
        Func<GrantFlowEntitlements420Exception, TResult> onGrantFlowEntitlements420Exception,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<NotFoundException, TResult> onNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetForbiddenException(out var forbiddenExceptionValue) => onForbiddenException(
                forbiddenExceptionValue),
            _ when TryGetGrantFlowEntitlements420Exception(
                out var grantFlowEntitlements420ExceptionValue) => onGrantFlowEntitlements420Exception(
                grantFlowEntitlements420ExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetNotFoundException(out var notFoundExceptionValue) => onNotFoundException(
                notFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GrantFlowEntitlements2Error)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<ForbiddenException> onForbiddenException,
        Action<GrantFlowEntitlements420Exception> onGrantFlowEntitlements420Exception,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<NotFoundException> onNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetForbiddenException(out var forbiddenExceptionValue)) onForbiddenException(
            forbiddenExceptionValue);
        else if (TryGetGrantFlowEntitlements420Exception(
            out var grantFlowEntitlements420ExceptionValue)) onGrantFlowEntitlements420Exception(
            grantFlowEntitlements420ExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetNotFoundException(out var notFoundExceptionValue)) onNotFoundException(notFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GrantFlowEntitlements2Error)} holds no value.");
    }

    private static Task<GrantFlowEntitlements2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            403 => response.Json<ForbiddenException>().As(AsForbiddenException),
            404 => response.Json<NotFoundException>().As(AsNotFoundException),
            420 => response.Json<GrantFlowEntitlements420Exception>().As(AsGrantFlowEntitlements420Exception),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GrantFlowEntitlements2Error> Response { get; } = new(Create);
}
