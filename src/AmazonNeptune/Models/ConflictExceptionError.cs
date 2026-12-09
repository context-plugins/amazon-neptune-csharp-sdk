using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;
using AmazonNeptune.Models.Enums;

namespace AmazonNeptune.Models;

public record ConflictExceptionError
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
    /// The reason for the conflict exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public ReasonAmazonNeptuneExporttasksApi? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
