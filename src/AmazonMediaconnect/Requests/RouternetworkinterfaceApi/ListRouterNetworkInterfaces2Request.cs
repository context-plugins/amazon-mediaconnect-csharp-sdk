using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

/// <summary>
/// The inputs of the ListRouterNetworkInterfaces2 operation.
/// </summary>
public sealed record ListRouterNetworkInterfaces2Request
{
    /// <summary>
    /// The maximum number of router network interfaces to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public V1RouterNetworkInterfacesRequest? Body { get; init; }
}
