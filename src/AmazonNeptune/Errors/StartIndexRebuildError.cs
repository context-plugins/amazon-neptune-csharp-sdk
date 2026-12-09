using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonNeptune.Core.ErrorResponse;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models;

namespace AmazonNeptune.Errors;

public sealed class StartIndexRebuildError : ApiError
{
    private readonly Optional<ClientTimeoutException> _clientTimeoutExceptionValue;

    private readonly Optional<ConcurrentModificationException> _concurrentModificationExceptionValue;

    private readonly Optional<ConstraintViolationException> _constraintViolationExceptionValue;

    private readonly Optional<MethodNotAllowedException> _methodNotAllowedExceptionValue;

    private readonly Optional<NeptuneDbAccessDeniedException> _neptuneDbAccessDeniedExceptionValue;

    private readonly Optional<NeptuneDbResourceNotFoundException> _neptuneDbResourceNotFoundExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private StartIndexRebuildError(Optional<ClientTimeoutException> clientTimeoutExceptionValue,
        Optional<ConcurrentModificationException> concurrentModificationExceptionValue,
        Optional<ConstraintViolationException> constraintViolationExceptionValue,
        Optional<MethodNotAllowedException> methodNotAllowedExceptionValue,
        Optional<NeptuneDbAccessDeniedException> neptuneDbAccessDeniedExceptionValue,
        Optional<NeptuneDbResourceNotFoundException> neptuneDbResourceNotFoundExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _clientTimeoutExceptionValue = clientTimeoutExceptionValue;
        _concurrentModificationExceptionValue = concurrentModificationExceptionValue;
        _constraintViolationExceptionValue = constraintViolationExceptionValue;
        _methodNotAllowedExceptionValue = methodNotAllowedExceptionValue;
        _neptuneDbAccessDeniedExceptionValue = neptuneDbAccessDeniedExceptionValue;
        _neptuneDbResourceNotFoundExceptionValue = neptuneDbResourceNotFoundExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
    }

    private static StartIndexRebuildError AsClientTimeoutException(ClientTimeoutException value) =>
        new(
            Optional<ClientTimeoutException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static StartIndexRebuildError AsConcurrentModificationException(ConcurrentModificationException value) =>
        new(
            default,
            Optional<ConcurrentModificationException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static StartIndexRebuildError AsConstraintViolationException(ConstraintViolationException value) =>
        new(
            default,
            default,
            Optional<ConstraintViolationException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static StartIndexRebuildError AsMethodNotAllowedException(MethodNotAllowedException value) =>
        new(
            default,
            default,
            default,
            Optional<MethodNotAllowedException>.Some(value),
            default,
            default,
            default,
            default);

    private static StartIndexRebuildError AsNeptuneDbAccessDeniedException(NeptuneDbAccessDeniedException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<NeptuneDbAccessDeniedException>.Some(value),
            default,
            default,
            default);

    private static StartIndexRebuildError AsNeptuneDbResourceNotFoundException(NeptuneDbResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<NeptuneDbResourceNotFoundException>.Some(value),
            default,
            default);

    private static StartIndexRebuildError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<TooManyRequestsException>.Some(value),
            default);

    private static StartIndexRebuildError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetClientTimeoutException([NotNullWhen(true)] out ClientTimeoutException? value) =>
        _clientTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value) =>
        _concurrentModificationExceptionValue.TryGetValue(out value);

    public bool TryGetConstraintViolationException([NotNullWhen(true)] out ConstraintViolationException? value) =>
        _constraintViolationExceptionValue.TryGetValue(out value);

    public bool TryGetMethodNotAllowedException([NotNullWhen(true)] out MethodNotAllowedException? value) =>
        _methodNotAllowedExceptionValue.TryGetValue(out value);

    public bool TryGetNeptuneDbAccessDeniedException([NotNullWhen(true)] out NeptuneDbAccessDeniedException? value) =>
        _neptuneDbAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetNeptuneDbResourceNotFoundException([NotNullWhen(true)] out NeptuneDbResourceNotFoundException? value) =>
        _neptuneDbResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ClientTimeoutException, TResult> onClientTimeoutException,
        Func<ConcurrentModificationException, TResult> onConcurrentModificationException,
        Func<ConstraintViolationException, TResult> onConstraintViolationException,
        Func<MethodNotAllowedException, TResult> onMethodNotAllowedException,
        Func<NeptuneDbAccessDeniedException, TResult> onNeptuneDbAccessDeniedException,
        Func<NeptuneDbResourceNotFoundException, TResult> onNeptuneDbResourceNotFoundException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetClientTimeoutException(out var clientTimeoutExceptionValue) => onClientTimeoutException(
                clientTimeoutExceptionValue),
            _ when TryGetConcurrentModificationException(
                out var concurrentModificationExceptionValue) => onConcurrentModificationException(
                concurrentModificationExceptionValue),
            _ when TryGetConstraintViolationException(
                out var constraintViolationExceptionValue) => onConstraintViolationException(
                constraintViolationExceptionValue),
            _ when TryGetMethodNotAllowedException(
                out var methodNotAllowedExceptionValue) => onMethodNotAllowedException(methodNotAllowedExceptionValue),
            _ when TryGetNeptuneDbAccessDeniedException(
                out var neptuneDbAccessDeniedExceptionValue) => onNeptuneDbAccessDeniedException(
                neptuneDbAccessDeniedExceptionValue),
            _ when TryGetNeptuneDbResourceNotFoundException(
                out var neptuneDbResourceNotFoundExceptionValue) => onNeptuneDbResourceNotFoundException(
                neptuneDbResourceNotFoundExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartIndexRebuildError)} holds no value.")
        };

    public void Match(Action<ClientTimeoutException> onClientTimeoutException,
        Action<ConcurrentModificationException> onConcurrentModificationException,
        Action<ConstraintViolationException> onConstraintViolationException,
        Action<MethodNotAllowedException> onMethodNotAllowedException,
        Action<NeptuneDbAccessDeniedException> onNeptuneDbAccessDeniedException,
        Action<NeptuneDbResourceNotFoundException> onNeptuneDbResourceNotFoundException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<RawError> otherwise)
    {
        if (TryGetClientTimeoutException(out var clientTimeoutExceptionValue)) onClientTimeoutException(
            clientTimeoutExceptionValue);
        else if (TryGetConcurrentModificationException(
            out var concurrentModificationExceptionValue)) onConcurrentModificationException(
            concurrentModificationExceptionValue);
        else if (TryGetConstraintViolationException(
            out var constraintViolationExceptionValue)) onConstraintViolationException(
            constraintViolationExceptionValue);
        else if (TryGetMethodNotAllowedException(out var methodNotAllowedExceptionValue)) onMethodNotAllowedException(
            methodNotAllowedExceptionValue);
        else if (TryGetNeptuneDbAccessDeniedException(
            out var neptuneDbAccessDeniedExceptionValue)) onNeptuneDbAccessDeniedException(
            neptuneDbAccessDeniedExceptionValue);
        else if (TryGetNeptuneDbResourceNotFoundException(
            out var neptuneDbResourceNotFoundExceptionValue)) onNeptuneDbResourceNotFoundException(
            neptuneDbResourceNotFoundExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartIndexRebuildError)} holds no value.");
    }

    private static Task<StartIndexRebuildError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConstraintViolationException>().As(AsConstraintViolationException),
            403 => response.Json<NeptuneDbAccessDeniedException>().As(AsNeptuneDbAccessDeniedException),
            404 => response.Json<NeptuneDbResourceNotFoundException>().As(AsNeptuneDbResourceNotFoundException),
            405 => response.Json<MethodNotAllowedException>().As(AsMethodNotAllowedException),
            408 => response.Json<ClientTimeoutException>().As(AsClientTimeoutException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<ConcurrentModificationException>().As(AsConcurrentModificationException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartIndexRebuildError> Response { get; } = new(Create);
}
