using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonNeptune.Core.ErrorResponse;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models;

namespace AmazonNeptune.Errors;

public sealed class ExecuteOpenCypherExplainQueryError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<CancelledByMaintenanceException> _cancelledByMaintenanceExceptionValue;

    private readonly Optional<ClientTimeoutException> _clientTimeoutExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private ExecuteOpenCypherExplainQueryError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<CancelledByMaintenanceException> cancelledByMaintenanceExceptionValue,
        Optional<ClientTimeoutException> clientTimeoutExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _cancelledByMaintenanceExceptionValue = cancelledByMaintenanceExceptionValue;
        _clientTimeoutExceptionValue = clientTimeoutExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static ExecuteOpenCypherExplainQueryError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default, default);

    private static ExecuteOpenCypherExplainQueryError AsCancelledByMaintenanceException(CancelledByMaintenanceException value) =>
        new(default, Optional<CancelledByMaintenanceException>.Some(value), default, default, default);

    private static ExecuteOpenCypherExplainQueryError AsClientTimeoutException(ClientTimeoutException value) =>
        new(default, default, Optional<ClientTimeoutException>.Some(value), default, default);

    private static ExecuteOpenCypherExplainQueryError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(default, default, default, Optional<TooManyRequestsException>.Some(value), default);

    private static ExecuteOpenCypherExplainQueryError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetCancelledByMaintenanceException([NotNullWhen(true)] out CancelledByMaintenanceException? value) =>
        _cancelledByMaintenanceExceptionValue.TryGetValue(out value);

    public bool TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value) =>
        _clientTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<CancelledByMaintenanceException, TResult> onCancelledByMaintenanceException,
        Func<ClientTimeoutException, TResult> onClientTimeoutException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetCancelledByMaintenanceException(
                out var cancelledByMaintenanceExceptionValue) => onCancelledByMaintenanceException(
                cancelledByMaintenanceExceptionValue),
            _ when TryGetClientTimeoutException(out var clientTimeoutExceptionValue) => onClientTimeoutException(
                clientTimeoutExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ExecuteOpenCypherExplainQueryError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<CancelledByMaintenanceException> onCancelledByMaintenanceException,
        Action<ClientTimeoutException> onClientTimeoutException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetCancelledByMaintenanceException(
            out var cancelledByMaintenanceExceptionValue)) onCancelledByMaintenanceException(
            cancelledByMaintenanceExceptionValue);
        else if (TryGetClientTimeoutException(out var clientTimeoutExceptionValue)) onClientTimeoutException(
            clientTimeoutExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ExecuteOpenCypherExplainQueryError)} holds no value.");
    }

    private static Task<ExecuteOpenCypherExplainQueryError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            408 => response.Json<ClientTimeoutException>().As(AsClientTimeoutException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<CancelledByMaintenanceException>().As(AsCancelledByMaintenanceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExecuteOpenCypherExplainQueryError> Response { get; } = new(Create);
}
