namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFlowSourceThumbnail operation.
/// </summary>
public sealed record DescribeFlowSourceThumbnailRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    public required string FlowArn { get; init; }
}
