using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Bridges;

/// <summary>
/// The inputs of the CreateBridge operation.
/// </summary>
public sealed record CreateBridgeRequest
{
    public V1BridgesRequest? Body { get; init; }
}
