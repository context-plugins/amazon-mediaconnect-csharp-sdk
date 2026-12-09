using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.SourceApi;

/// <summary>
/// The inputs of the AddFlowSources2 operation.
/// </summary>
public sealed record AddFlowSources2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsSourceRequest? Body { get; init; }
}
