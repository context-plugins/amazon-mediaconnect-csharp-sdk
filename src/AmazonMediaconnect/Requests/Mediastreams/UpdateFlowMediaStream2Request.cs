using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Mediastreams;

/// <summary>
/// The inputs of the UpdateFlowMediaStream2 operation.
/// </summary>
public sealed record UpdateFlowMediaStream2Request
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
