namespace AmazonMediaconnect.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the MediaConnect resource for which to list the tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
