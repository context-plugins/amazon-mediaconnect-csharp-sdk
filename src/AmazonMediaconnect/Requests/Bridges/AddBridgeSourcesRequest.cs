using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the AddBridgeSources operation.
/// </summary>
public sealed record AddBridgeSourcesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesSourcesRequest? Body { get; init; }
}
