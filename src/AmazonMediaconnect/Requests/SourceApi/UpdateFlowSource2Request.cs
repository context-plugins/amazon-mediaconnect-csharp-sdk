using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.SourceApi;

/// <summary>
/// The inputs of the UpdateFlowSource2 operation.
/// </summary>
public sealed record UpdateFlowSource2Request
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
