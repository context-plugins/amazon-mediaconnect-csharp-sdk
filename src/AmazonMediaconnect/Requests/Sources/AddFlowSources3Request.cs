using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Sources;

/// <summary>
/// The inputs of the AddFlowSources3 operation.
/// </summary>
public sealed record AddFlowSources3Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsSourceRequest? Body { get; init; }
}
