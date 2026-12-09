namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the RemoveFlowSource operation.
/// </summary>
public sealed record RemoveFlowSourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to remove a source from.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The ARN of the source that you want to remove.
    /// </summary>
    public required string SourceArn { get; init; }
}
