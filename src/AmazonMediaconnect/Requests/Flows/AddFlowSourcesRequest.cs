using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the AddFlowSources operation.
/// </summary>
public sealed record AddFlowSourcesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsSourceRequest? Body { get; init; }
}
