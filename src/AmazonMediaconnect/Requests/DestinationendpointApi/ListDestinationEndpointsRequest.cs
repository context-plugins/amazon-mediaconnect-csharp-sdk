using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.DestinationendpointApi;

/// <summary>
/// The inputs of the ListDestinationEndpoints operation.
/// </summary>
public sealed record ListDestinationEndpointsRequest
{
    /// <summary>
    /// The maximum number of results to return in a single request. The valid range is 1 to 100. If you don't specify a value, the service returns up to 100 results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token that identifies the next page of results to return. Use the token that a previous request returned.
    /// </summary>
    public string? NextToken { get; init; }

    public V1DestinationEndpointsRequest? Body { get; init; }
}
