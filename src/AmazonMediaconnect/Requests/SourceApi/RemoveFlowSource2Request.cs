namespace AmazonMediaconnect.Requests.SourceApi;

/// <summary>
/// The inputs of the RemoveFlowSource2 operation.
/// </summary>
public sealed record RemoveFlowSource2Request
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
