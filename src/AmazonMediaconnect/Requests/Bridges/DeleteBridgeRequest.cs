namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the DeleteBridge operation.
/// </summary>
public sealed record DeleteBridgeRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to delete.
    /// </summary>
    public required string BridgeArn { get; init; }
}
