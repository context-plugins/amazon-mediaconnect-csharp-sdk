using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Sources;

/// <summary>
/// The inputs of the UpdateBridgeSource2 operation.
/// </summary>
public sealed record UpdateBridgeSource2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bridge that you want to update.
    /// </summary>
    public required string BridgeArn { get; init; }

    /// <summary>
    /// The name of the source that you want to update.
    /// </summary>
    public required string SourceName { get; init; }

    public V1BridgesSourcesRequestUpdateBridgeSource? Body { get; init; }
}
