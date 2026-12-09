using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the ListRouterOutputs operation.
/// </summary>
public sealed record ListRouterOutputsRequest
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
