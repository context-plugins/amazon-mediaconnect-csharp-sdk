using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Outputs;

/// <summary>
/// The inputs of the AddFlowOutputs2 operation.
/// </summary>
public sealed record AddFlowOutputs2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to add outputs to.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsOutputsRequest? Body { get; init; }
}
