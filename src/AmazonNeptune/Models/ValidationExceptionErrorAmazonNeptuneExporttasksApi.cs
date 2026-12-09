using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record ValidationExceptionErrorAmazonNeptuneExporttasksApi
{
    /// <summary>
    /// A message describing the problem.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason that the resource could not be validated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public ReasonConstraintviolation? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
