namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the RemoveFlowVpcInterface operation.
/// </summary>
public sealed record RemoveFlowVpcInterfaceRequest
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
