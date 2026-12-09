using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the UpdateBridgeSource operation.
/// </summary>
public sealed record UpdateBridgeSourceRequest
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
