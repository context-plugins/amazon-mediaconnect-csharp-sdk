namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the RemoveFlowOutput operation.
/// </summary>
public sealed record RemoveFlowOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to remove an output from.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The ARN of the output that you want to remove.
    /// </summary>
    public required string OutputArn { get; init; }
}
