using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the ListRouterNetworkInterfaces operation.
/// </summary>
public sealed record ListRouterNetworkInterfacesRequest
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
