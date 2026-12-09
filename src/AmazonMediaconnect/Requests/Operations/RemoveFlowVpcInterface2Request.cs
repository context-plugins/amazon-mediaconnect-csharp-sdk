namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the RemoveFlowVpcInterface2 operation.
/// </summary>
public sealed record RemoveFlowVpcInterface2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to remove a VPC interface from.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The name of the VPC interface that you want to remove.
    /// </summary>
    public required string VpcInterfaceName { get; init; }
}
