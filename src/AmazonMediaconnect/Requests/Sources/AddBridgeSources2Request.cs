using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Sources;

/// <summary>
/// The inputs of the AddBridgeSources2 operation.
/// </summary>
public sealed record AddBridgeSources2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesSourcesRequest? Body { get; init; }
}
