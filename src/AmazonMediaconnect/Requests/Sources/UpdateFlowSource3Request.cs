using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Sources;

/// <summary>
/// The inputs of the UpdateFlowSource3 operation.
/// </summary>
public sealed record UpdateFlowSource3Request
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
