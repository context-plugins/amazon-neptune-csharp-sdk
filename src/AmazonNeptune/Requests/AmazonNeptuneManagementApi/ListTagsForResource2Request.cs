namespace AmazonNeptune.Requests.AmazonNeptuneManagementApi;

/// <summary>
/// The inputs of the ListTagsForResource2 operation.
/// </summary>
public sealed record ListTagsForResource2Request
{
    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
