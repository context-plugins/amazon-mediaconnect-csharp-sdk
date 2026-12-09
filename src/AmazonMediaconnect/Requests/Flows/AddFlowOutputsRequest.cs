using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the AddFlowOutputs operation.
/// </summary>
public sealed record AddFlowOutputsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to add outputs to.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsOutputsRequest? Body { get; init; }
}
