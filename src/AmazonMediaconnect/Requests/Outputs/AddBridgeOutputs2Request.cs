using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Outputs;

/// <summary>
/// The inputs of the AddBridgeOutputs2 operation.
/// </summary>
public sealed record AddBridgeOutputs2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    public V1BridgesOutputsRequest? Body { get; init; }
}
