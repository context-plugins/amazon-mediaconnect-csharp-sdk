using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.RouteroutputApi;

/// <summary>
/// The inputs of the ListRouterOutputs2 operation.
/// </summary>
public sealed record ListRouterOutputs2Request
{
    /// <summary>
    /// The maximum number of router outputs to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public V1RouterOutputsRequest? Body { get; init; }
}
