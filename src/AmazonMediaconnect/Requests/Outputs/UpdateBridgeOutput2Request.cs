using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Outputs;

/// <summary>
/// The inputs of the UpdateBridgeOutput2 operation.
/// </summary>
public sealed record UpdateBridgeOutput2Request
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
