using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMediaconnect.Core.ErrorResponse;
using AmazonMediaconnect.Core.Models;
using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Errors;

public sealed class UntagGlobalResourceError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<NotFoundException> _notFoundExceptionValue;

    private UntagGlobalResourceError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<NotFoundException> notFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _notFoundExceptionValue = notFoundExceptionValue;
    }

    private static UntagGlobalResourceError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default);

    private static UntagGlobalResourceError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(default, Optional<InternalServerErrorException>.Some(value), default, default);

    private static UntagGlobalResourceError AsNotFoundException(NotFoundException value) =>
        new(default, default, Optional<NotFoundException>.Some(value), default);

    private static UntagGlobalResourceError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value) =>
        _notFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<NotFoundException, TResult> onNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetNotFoundException(out var notFoundExceptionValue) => onNotFoundException(
                notFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UntagGlobalResourceError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<NotFoundException> onNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetNotFoundException(out var notFoundExceptionValue)) onNotFoundException(notFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UntagGlobalResourceError)} holds no value.");
    }

    private static Task<UntagGlobalResourceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            404 => response.Json<NotFoundException>().As(AsNotFoundException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UntagGlobalResourceError> Response { get; } = new(Create);
}
