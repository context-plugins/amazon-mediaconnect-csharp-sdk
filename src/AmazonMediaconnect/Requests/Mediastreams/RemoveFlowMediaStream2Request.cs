namespace AmazonMediaconnect.Requests.Mediastreams;

/// <summary>
/// The inputs of the RemoveFlowMediaStream2 operation.
/// </summary>
public sealed record RemoveFlowMediaStream2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The name of the media stream that you want to remove.
    /// </summary>
    public required string MediaStreamName { get; init; }
}
