using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Mediastreams;

/// <summary>
/// The inputs of the AddFlowMediaStreams2 operation.
/// </summary>
public sealed record AddFlowMediaStreams2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsMediaStreamsRequest? Body { get; init; }
}
