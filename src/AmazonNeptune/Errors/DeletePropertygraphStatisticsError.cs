using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonNeptune.Core.ErrorResponse;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models;

namespace AmazonNeptune.Errors;

public sealed class DeletePropertygraphStatisticsError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<ClientTimeoutException> _clientTimeoutExceptionValue;

    private readonly Optional<NeptuneDbAccessDeniedException> _neptuneDbAccessDeniedExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private DeletePropertygraphStatisticsError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<ClientTimeoutException> clientTimeoutExceptionValue,
        Optional<NeptuneDbAccessDeniedException> neptuneDbAccessDeniedExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _clientTimeoutExceptionValue = clientTimeoutExceptionValue;
        _neptuneDbAccessDeniedExceptionValue = neptuneDbAccessDeniedExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static DeletePropertygraphStatisticsError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default, default);

    private static DeletePropertygraphStatisticsError AsClientTimeoutException(ClientTimeoutException value) =>
        new(default, Optional<ClientTimeoutException>.Some(value), default, default, default);

    private static DeletePropertygraphStatisticsError AsNeptuneDbAccessDeniedException(NeptuneDbAccessDeniedException value) =>
        new(default, default, Optional<NeptuneDbAccessDeniedException>.Some(value), default, default);

    private static DeletePropertygraphStatisticsError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(default, default, default, Optional<TooManyRequestsException>.Some(value), default);

    private static DeletePropertygraphStatisticsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value) =>
        _clientTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value) =>
        _neptuneDbAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<ClientTimeoutException, TResult> onClientTimeoutException,
        Func<NeptuneDbAccessDeniedException, TResult> onNeptuneDbAccessDeniedException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetClientTimeoutException(out var clientTimeoutExceptionValue) => onClientTimeoutException(
                clientTimeoutExceptionValue),
            _ when TryGetNeptuneDbAccessDeniedException(
                out var neptuneDbAccessDeniedExceptionValue) => onNeptuneDbAccessDeniedException(
                neptuneDbAccessDeniedExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeletePropertygraphStatisticsError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<ClientTimeoutException> onClientTimeoutException,
        Action<NeptuneDbAccessDeniedException> onNeptuneDbAccessDeniedException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetClientTimeoutException(out var clientTimeoutExceptionValue)) onClientTimeoutException(
            clientTimeoutExceptionValue);
        else if (TryGetNeptuneDbAccessDeniedException(
            out var neptuneDbAccessDeniedExceptionValue)) onNeptuneDbAccessDeniedException(
            neptuneDbAccessDeniedExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeletePropertygraphStatisticsError)} holds no value.");
    }

    private static Task<DeletePropertygraphStatisticsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            403 => response.Json<NeptuneDbAccessDeniedException>().As(AsNeptuneDbAccessDeniedException),
            408 => response.Json<ClientTimeoutException>().As(AsClientTimeoutException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeletePropertygraphStatisticsError> Response { get; } = new(Create);
}
