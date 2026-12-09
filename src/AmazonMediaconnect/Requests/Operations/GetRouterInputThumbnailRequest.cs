namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the GetRouterInputThumbnail operation.
/// </summary>
public sealed record GetRouterInputThumbnailRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input that you want to see a thumbnail of.
    /// </summary>
    public required string Arn { get; init; }
}
