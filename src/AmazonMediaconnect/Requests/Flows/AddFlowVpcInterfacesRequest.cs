using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the AddFlowVpcInterfaces operation.
/// </summary>
public sealed record AddFlowVpcInterfacesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsVpcInterfacesRequest? Body { get; init; }
}
