using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the UpdateFlowMediaStream operation.
/// </summary>
public sealed record UpdateFlowMediaStreamRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that is associated with the media stream that you updated.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The media stream that you updated.
    /// </summary>
    public required string MediaStreamName { get; init; }

    public V1FlowsMediaStreamsRequestUpdateFlowMediaStream? Body { get; init; }
}
