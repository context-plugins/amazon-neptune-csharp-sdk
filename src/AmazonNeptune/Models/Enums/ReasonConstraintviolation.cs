using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Enum;

namespace AmazonNeptune.Models.Enums;

/// <summary>
/// The reason that the resource could not be validated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonConstraintviolation>))]
public sealed class ReasonConstraintviolation : OpenStringEnum<ReasonConstraintviolation>
{
    private ReasonConstraintviolation(string value) : base(value)
    {
    }

    public static readonly ReasonConstraintviolation ConstraintViolation = new("CONSTRAINT_VIOLATION");

    public static readonly ReasonConstraintviolation IllegalArgument = new("ILLEGAL_ARGUMENT");

    public static readonly ReasonConstraintviolation MalformedQuery = new("MALFORMED_QUERY");

    public static readonly ReasonConstraintviolation QueryCancelled = new("QUERY_CANCELLED");

    public static readonly ReasonConstraintviolation QueryTooLarge = new("QUERY_TOO_LARGE");

    public static readonly ReasonConstraintviolation UnsupportedOperation = new("UNSUPPORTED_OPERATION");

    public static readonly ReasonConstraintviolation BadRequest = new("BAD_REQUEST");

    public TResult Match<TResult>(Func<TResult> onConstraintViolation,
        Func<TResult> onIllegalArgument,
        Func<TResult> onMalformedQuery,
        Func<TResult> onQueryCancelled,
        Func<TResult> onQueryTooLarge,
        Func<TResult> onUnsupportedOperation,
        Func<TResult> onBadRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConstraintViolation => onConstraintViolation(),
            _ when this == IllegalArgument => onIllegalArgument(),
            _ when this == MalformedQuery => onMalformedQuery(),
            _ when this == QueryCancelled => onQueryCancelled(),
            _ when this == QueryTooLarge => onQueryTooLarge(),
            _ when this == UnsupportedOperation => onUnsupportedOperation(),
            _ when this == BadRequest => onBadRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onConstraintViolation,
        Action onIllegalArgument,
        Action onMalformedQuery,
        Action onQueryCancelled,
        Action onQueryTooLarge,
        Action onUnsupportedOperation,
        Action onBadRequest,
        Action<string> otherwise)
    {
        if (this == ConstraintViolation) onConstraintViolation();
        else if (this == IllegalArgument) onIllegalArgument();
        else if (this == MalformedQuery) onMalformedQuery();
        else if (this == QueryCancelled) onQueryCancelled();
        else if (this == QueryTooLarge) onQueryTooLarge();
        else if (this == UnsupportedOperation) onUnsupportedOperation();
        else if (this == BadRequest) onBadRequest();
        else otherwise(Value);
    }
}
