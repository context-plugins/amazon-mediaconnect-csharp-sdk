using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the UpdateBridgeState operation.
/// </summary>
public sealed record UpdateBridgeStateRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update the state of.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesStateRequest? Body { get; init; }
}
