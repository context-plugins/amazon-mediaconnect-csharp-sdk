namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFlowSourceMetadata operation.
/// </summary>
public sealed record DescribeFlowSourceMetadataRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    public required string FlowArn { get; init; }
}
