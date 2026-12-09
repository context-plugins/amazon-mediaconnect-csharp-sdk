namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the DeleteFlow operation.
/// </summary>
public sealed record DeleteFlowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to delete.
    /// </summary>
    public required string FlowArn { get; init; }
}
