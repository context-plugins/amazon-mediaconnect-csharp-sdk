namespace AmazonMediaconnect.Requests.Outputs;

/// <summary>
/// The inputs of the RemoveBridgeOutput2 operation.
/// </summary>
public sealed record RemoveBridgeOutput2Request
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
