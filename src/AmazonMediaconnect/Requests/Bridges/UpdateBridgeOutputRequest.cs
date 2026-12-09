using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the UpdateBridgeOutput operation.
/// </summary>
public sealed record UpdateBridgeOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    /// <summary>
    /// Tname of the output that you want to update.
    /// </summary>
    public required string OutputName { get; init; }

    public V1BridgesOutputsRequestUpdateBridgeOutput? Body { get; init; }
}
