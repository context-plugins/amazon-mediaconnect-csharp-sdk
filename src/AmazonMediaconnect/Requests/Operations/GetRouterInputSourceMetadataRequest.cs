namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the GetRouterInputSourceMetadata operation.
/// </summary>
public sealed record GetRouterInputSourceMetadataRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router input to retrieve metadata for.
    /// </summary>
    public required string Arn { get; init; }
}
