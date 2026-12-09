namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the DescribeFlow operation.
/// </summary>
public sealed record DescribeFlowRequest
{
    /// <summary>
    /// The ARN of the flow that you want to describe.
    /// </summary>
    public required string FlowArn { get; init; }
}
