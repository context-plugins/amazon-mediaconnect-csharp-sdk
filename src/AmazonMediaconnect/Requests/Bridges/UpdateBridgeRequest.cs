using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the UpdateBridge operation.
/// </summary>
public sealed record UpdateBridgeRequest
{
    /// <summary>
    /// TheAmazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesRequestUpdateBridge? Body { get; init; }
}
