using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonNeptune.Core.ErrorResponse;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models;

namespace AmazonNeptune.Errors;

public sealed class ListExportTasksError : ApiError
{
    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionAmazonNeptuneExporttasksApi> _validationExceptionAmazonNeptuneExporttasksApiValue;

    private ListExportTasksError(Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionAmazonNeptuneExporttasksApi> validationExceptionAmazonNeptuneExporttasksApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionAmazonNeptuneExporttasksApiValue = validationExceptionAmazonNeptuneExporttasksApiValue;
    }

    private static ListExportTasksError AsInternalServerException(InternalServerException value) =>
        new(Optional<InternalServerException>.Some(value), default, default, default, default);

    private static ListExportTasksError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static ListExportTasksError AsThrottlingException(ThrottlingException value) =>
        new(default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static ListExportTasksError AsValidationExceptionAmazonNeptuneExporttasksApi(ValidationExceptionAmazonNeptuneExporttasksApi value) =>
        new(default, default, default, Optional<ValidationExceptionAmazonNeptuneExporttasksApi>.Some(value), default);

    private static ListExportTasksError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionAmazonNeptuneExporttasksApi([NotNullWhen(true)] out ValidationExceptionAmazonNeptuneExporttasksApi? value) =>
        _validationExceptionAmazonNeptuneExporttasksApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionAmazonNeptuneExporttasksApi, TResult> onValidationExceptionAmazonNeptuneExporttasksApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionAmazonNeptuneExporttasksApi(
                out var validationExceptionAmazonNeptuneExporttasksApiValue) => onValidationExceptionAmazonNeptuneExporttasksApi(
                validationExceptionAmazonNeptuneExporttasksApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListExportTasksError)} holds no value.")
        };

    public void Match(Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionAmazonNeptuneExporttasksApi> onValidationExceptionAmazonNeptuneExporttasksApi,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionAmazonNeptuneExporttasksApi(
            out var validationExceptionAmazonNeptuneExporttasksApiValue)) onValidationExceptionAmazonNeptuneExporttasksApi(
            validationExceptionAmazonNeptuneExporttasksApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListExportTasksError)} holds no value.");
    }

    private static Task<ListExportTasksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionAmazonNeptuneExporttasksApi>().As(
                AsValidationExceptionAmazonNeptuneExporttasksApi),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListExportTasksError> Response { get; } = new(Create);
}
