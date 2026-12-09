using System;
using System.Text.Json.Serialization;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune.Models;

public record ActionDescribeValidDbInstanceModificationsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeValidDBInstanceModifications";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2014-10-31";

    /// <summary>
    /// The customer identifier or the ARN of your DB instance.
    /// </summary>
    [JsonPropertyName("DBInstanceIdentifier")]
    public required string DbInstanceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
