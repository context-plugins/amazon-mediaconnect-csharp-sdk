namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the DescribeBridge operation.
/// </summary>
public sealed record DescribeBridgeRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to describe.
    /// </summary>
    public required string BridgeArn { get; init; }
}
