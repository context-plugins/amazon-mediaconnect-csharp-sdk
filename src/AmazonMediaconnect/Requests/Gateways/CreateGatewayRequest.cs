using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Gateways;

/// <summary>
/// The inputs of the CreateGateway operation.
/// </summary>
public sealed record CreateGatewayRequest
{
    public V1GatewaysRequest? Body { get; init; }
}
