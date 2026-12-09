using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the AddBridgeOutputs operation.
/// </summary>
public sealed record AddBridgeOutputsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesOutputsRequest? Body { get; init; }
}
