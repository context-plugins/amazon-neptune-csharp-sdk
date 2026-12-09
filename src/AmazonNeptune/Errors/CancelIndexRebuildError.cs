using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonNeptune.Core.ErrorResponse;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models;

namespace AmazonNeptune.Errors;

public sealed class CancelIndexRebuildError : ApiError
{
    private readonly Optional<CancelledByMaintenanceException> _cancelledByMaintenanceExceptionValue;

    private readonly Optional<ClientTimeoutException> _clientTimeoutExceptionValue;

    private readonly Optional<ConstraintViolationException> _constraintViolationExceptionValue;

    private readonly Optional<MethodNotAllowedException> _methodNotAllowedExceptionValue;

    private readonly Optional<NeptuneDbAccessDeniedException> _neptuneDbAccessDeniedExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private CancelIndexRebuildError(Optional<CancelledByMaintenanceException> cancelledByMaintenanceExceptionValue,
        Optional<ClientTimeoutException> clientTimeoutExceptionValue,
        Optional<ConstraintViolationException> constraintViolationExceptionValue,
        Optional<MethodNotAllowedException> methodNotAllowedExceptionValue,
        Optional<NeptuneDbAccessDeniedException> neptuneDbAccessDeniedExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _cancelledByMaintenanceExceptionValue = cancelledByMaintenanceExceptionValue;
        _clientTimeoutExceptionValue = clientTimeoutExceptionValue;
        _constraintViolationExceptionValue = constraintViolationExceptionValue;
        _methodNotAllowedExceptionValue = methodNotAllowedExceptionValue;
        _neptuneDbAccessDeniedExceptionValue = neptuneDbAccessDeniedExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static CancelIndexRebuildError AsCancelledByMaintenanceException(CancelledByMaintenanceException value) =>
        new(
            Optional<CancelledByMaintenanceException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static CancelIndexRebuildError AsClientTimeoutException(ClientTimeoutException value) =>
        new(default, Optional<ClientTimeoutException>.Some(value), default, default, default, default, default);

    private static CancelIndexRebuildError AsConstraintViolationException(ConstraintViolationException value) =>
        new(default, default, Optional<ConstraintViolationException>.Some(value), default, default, default, default);

    private static CancelIndexRebuildError AsMethodNotAllowedException(MethodNotAllowedException value) =>
        new(default, default, default, Optional<MethodNotAllowedException>.Some(value), default, default, default);

    private static CancelIndexRebuildError AsNeptuneDbAccessDeniedException(NeptuneDbAccessDeniedException value) =>
        new(default, default, default, default, Optional<NeptuneDbAccessDeniedException>.Some(value), default, default);

    private static CancelIndexRebuildError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(default, default, default, default, default, Optional<TooManyRequestsException>.Some(value), default);

    private static CancelIndexRebuildError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCancelledByMaintenanceException([NotNullWhen(true)] out CancelledByMaintenanceException? value) =>
        _cancelledByMaintenanceExceptionValue.TryGetValue(out value);

    public bool TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value) =>
        _clientTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value) =>
        _constraintViolationExceptionValue.TryGetValue(out value);

    public bool TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value) =>
        _methodNotAllowedExceptionValue.TryGetValue(out value);

    public bool TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value) =>
        _neptuneDbAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CancelledByMaintenanceException, TResult> onCancelledByMaintenanceException,
        Func<ClientTimeoutException, TResult> onClientTimeoutException,
        Func<ConstraintViolationException, TResult> onConstraintViolationException,
        Func<MethodNotAllowedException, TResult> onMethodNotAllowedException,
        Func<NeptuneDbAccessDeniedException, TResult> onNeptuneDbAccessDeniedException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCancelledByMaintenanceException(
                out var cancelledByMaintenanceExceptionValue) => onCancelledByMaintenanceException(
                cancelledByMaintenanceExceptionValue),
            _ when TryGetClientTimeoutException(out var clientTimeoutExceptionValue) => onClientTimeoutException(
                clientTimeoutExceptionValue),
            _ when TryGetConstraintViolationException(
                out var constraintViolationExceptionValue) => onConstraintViolationException(
                constraintViolationExceptionValue),
            _ when TryGetMethodNotAllowedException(
                out var methodNotAllowedExceptionValue) => onMethodNotAllowedException(methodNotAllowedExceptionValue),
            _ when TryGetNeptuneDbAccessDeniedException(
                out var neptuneDbAccessDeniedExceptionValue) => onNeptuneDbAccessDeniedException(
                neptuneDbAccessDeniedExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CancelIndexRebuildError)} holds no value.")
        };

    public void Match(Action<CancelledByMaintenanceException> onCancelledByMaintenanceException,
        Action<ClientTimeoutException> onClientTimeoutException,
        Action<ConstraintViolationException> onConstraintViolationException,
        Action<MethodNotAllowedException> onMethodNotAllowedException,
        Action<NeptuneDbAccessDeniedException> onNeptuneDbAccessDeniedException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetCancelledByMaintenanceException(
            out var cancelledByMaintenanceExceptionValue)) onCancelledByMaintenanceException(
            cancelledByMaintenanceExceptionValue);
        else if (TryGetClientTimeoutException(out var clientTimeoutExceptionValue)) onClientTimeoutException(
            clientTimeoutExceptionValue);
        else if (TryGetConstraintViolationException(
            out var constraintViolationExceptionValue)) onConstraintViolationException(
            constraintViolationExceptionValue);
        else if (TryGetMethodNotAllowedException(out var methodNotAllowedExceptionValue)) onMethodNotAllowedException(
            methodNotAllowedExceptionValue);
        else if (TryGetNeptuneDbAccessDeniedException(
            out var neptuneDbAccessDeniedExceptionValue)) onNeptuneDbAccessDeniedException(
            neptuneDbAccessDeniedExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CancelIndexRebuildError)} holds no value.");
    }

    private static Task<CancelIndexRebuildError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConstraintViolationException>().As(AsConstraintViolationException),
            403 => response.Json<NeptuneDbAccessDeniedException>().As(AsNeptuneDbAccessDeniedException),
            405 => response.Json<MethodNotAllowedException>().As(AsMethodNotAllowedException),
            408 => response.Json<ClientTimeoutException>().As(AsClientTimeoutException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<CancelledByMaintenanceException>().As(AsCancelledByMaintenanceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CancelIndexRebuildError> Response { get; } = new(Create);
}
