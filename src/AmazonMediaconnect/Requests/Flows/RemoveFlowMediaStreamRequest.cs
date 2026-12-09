namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the RemoveFlowMediaStream operation.
/// </summary>
public sealed record RemoveFlowMediaStreamRequest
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
