using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateBridgeState2 operation.
/// </summary>
public sealed record UpdateBridgeState2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update the state of.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesStateRequest? Body { get; init; }
}
