namespace AmazonMediaconnect.Requests.Outputs;

/// <summary>
/// The inputs of the RemoveFlowOutput2 operation.
/// </summary>
public sealed record RemoveFlowOutput2Request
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
