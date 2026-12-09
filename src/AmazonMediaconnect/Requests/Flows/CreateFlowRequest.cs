using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the CreateFlow operation.
/// </summary>
public sealed record CreateFlowRequest
{
    public V1FlowsRequest? Body { get; init; }
}
