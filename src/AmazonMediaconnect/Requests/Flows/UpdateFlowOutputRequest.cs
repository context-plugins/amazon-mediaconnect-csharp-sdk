using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the UpdateFlowOutput operation.
/// </summary>
public sealed record UpdateFlowOutputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that is associated with the output that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The ARN of the output that you want to update.
    /// </summary>
    public required string OutputArn { get; init; }

    public V1FlowsOutputsRequestUpdateFlowOutput? Body { get; init; }
}
