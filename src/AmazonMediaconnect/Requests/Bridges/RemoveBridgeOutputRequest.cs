namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the RemoveBridgeOutput operation.
/// </summary>
public sealed record RemoveBridgeOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    /// <summary>
    /// The name of the bridge output that you want to remove.
    /// </summary>
    public required string OutputName { get; init; }
}
