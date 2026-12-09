using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

/// <summary>
/// The inputs of the CreateRouterNetworkInterface operation.
/// </summary>
public sealed record CreateRouterNetworkInterfaceRequest
{
    public V1RouterNetworkInterfaceRequest? Body { get; init; }
}
