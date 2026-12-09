using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the UpdateFlowSource operation.
/// </summary>
public sealed record UpdateFlowSourceRequest
{
    /// <summary>
    /// The ARN of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    /// <summary>
    /// The ARN of the source that you want to update.
    /// </summary>
    public required string SourceArn { get; init; }

    public V1FlowsSourceRequestUpdateFlowSource? Body { get; init; }
}
