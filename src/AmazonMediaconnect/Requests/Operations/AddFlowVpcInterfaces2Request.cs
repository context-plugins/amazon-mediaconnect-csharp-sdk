using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the AddFlowVpcInterfaces2 operation.
/// </summary>
public sealed record AddFlowVpcInterfaces2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsVpcInterfacesRequest? Body { get; init; }
}
