using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.SourceendpointApi;

/// <summary>
/// The inputs of the RegisterSourceEndpoint operation.
/// </summary>
public sealed record RegisterSourceEndpointRequest
{
    public V1SourceEndpointRequest? Body { get; init; }
}
