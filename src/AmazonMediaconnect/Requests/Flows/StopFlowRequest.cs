namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the StopFlow operation.
/// </summary>
public sealed record StopFlowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to stop.
    /// </summary>
    public required string FlowArn { get; init; }
}
