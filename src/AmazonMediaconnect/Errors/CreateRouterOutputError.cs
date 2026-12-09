using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMediaconnect.Core.ErrorResponse;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Errors;

public sealed class CreateRouterOutputError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ForbiddenException> _forbiddenExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<RouterOutputServiceQuotaExceededException> _routerOutputServiceQuotaExceededExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private CreateRouterOutputError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<ForbiddenException> forbiddenExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<RouterOutputServiceQuotaExceededException> routerOutputServiceQuotaExceededExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _forbiddenExceptionValue = forbiddenExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _routerOutputServiceQuotaExceededExceptionValue = routerOutputServiceQuotaExceededExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static CreateRouterOutputError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default, default, default, default, default);

    private static CreateRouterOutputError AsConflictException(ConflictException value) =>
        new(default, Optional<ConflictException>.Some(value), default, default, default, default, default, default);

    private static CreateRouterOutputError AsForbiddenException(ForbiddenException value) =>
        new(default, default, Optional<ForbiddenException>.Some(value), default, default, default, default, default);

    private static CreateRouterOutputError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(
            default,
            default,
            default,
            Optional<InternalServerErrorException>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateRouterOutputError AsRouterOutputServiceQuotaExceededException(RouterOutputServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<RouterOutputServiceQuotaExceededException>.Some(value),
            default,
            default,
            default);

    private static CreateRouterOutputError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default);

    private static CreateRouterOutputError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<TooManyRequestsException>.Some(value),
            default);

    private static CreateRouterOutputError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value) =>
        _forbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetRouterOutputServiceQuotaExceededException([NotNullWhen(true)] out RouterOutputServiceQuotaExceededException? value) =>
        _routerOutputServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<ConflictException, TResult> onConflictException,
        Func<ForbiddenException, TResult> onForbiddenException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<RouterOutputServiceQuotaExceededException, TResult> onRouterOutputServiceQuotaExceededException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetForbiddenException(out var forbiddenExceptionValue) => onForbiddenException(
                forbiddenExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetRouterOutputServiceQuotaExceededException(
                out var routerOutputServiceQuotaExceededExceptionValue) => onRouterOutputServiceQuotaExceededException(
                routerOutputServiceQuotaExceededExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateRouterOutputError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<ConflictException> onConflictException,
        Action<ForbiddenException> onForbiddenException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<RouterOutputServiceQuotaExceededException> onRouterOutputServiceQuotaExceededException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetForbiddenException(out var forbiddenExceptionValue)) onForbiddenException(
            forbiddenExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetRouterOutputServiceQuotaExceededException(
            out var routerOutputServiceQuotaExceededExceptionValue)) onRouterOutputServiceQuotaExceededException(
            routerOutputServiceQuotaExceededExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateRouterOutputError)} holds no value.");
    }

    private static Task<CreateRouterOutputError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            403 => response.Json<ForbiddenException>().As(AsForbiddenException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            420 => response.Json<RouterOutputServiceQuotaExceededException>().As(
                AsRouterOutputServiceQuotaExceededException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateRouterOutputError> Response { get; } = new(Create);
}
