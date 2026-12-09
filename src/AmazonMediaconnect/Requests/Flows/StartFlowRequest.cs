namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the StartFlow operation.
/// </summary>
public sealed record StartFlowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to start.
    /// </summary>
    public required string FlowArn { get; init; }
}
