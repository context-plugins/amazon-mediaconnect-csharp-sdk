namespace AmazonMediaconnect.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForGlobalResource operation.
/// </summary>
public sealed record ListTagsForGlobalResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the global resource whose tags you want to list.
    /// </summary>
    public required string ResourceArn { get; init; }
}
