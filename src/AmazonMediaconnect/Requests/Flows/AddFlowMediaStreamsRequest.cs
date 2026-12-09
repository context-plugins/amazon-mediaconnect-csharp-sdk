using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the AddFlowMediaStreams operation.
/// </summary>
public sealed record AddFlowMediaStreamsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsMediaStreamsRequest? Body { get; init; }
}
