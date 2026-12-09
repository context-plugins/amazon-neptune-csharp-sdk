using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record TooManyRequestsExceptionError
{
    /// <summary>
    /// A detailed message describing the problem.
    /// </summary>
    [JsonPropertyName("detailedMessage")]
    public required string DetailedMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the request that could not be processed for this reason.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The HTTP status code returned with the exception.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
