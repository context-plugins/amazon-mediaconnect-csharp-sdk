using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.DestinationendpointApi;

/// <summary>
/// The inputs of the RegisterDestinationEndpoint operation.
/// </summary>
public sealed record RegisterDestinationEndpointRequest
{
    public V1DestinationEndpointRequest? Body { get; init; }
}
