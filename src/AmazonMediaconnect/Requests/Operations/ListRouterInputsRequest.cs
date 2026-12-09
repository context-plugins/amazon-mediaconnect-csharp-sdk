using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Operations;

/// <summary>
/// The inputs of the ListRouterInputs operation.
/// </summary>
public sealed record ListRouterInputsRequest
{
    /// <summary>
    /// The maximum number of router inputs to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    public V1RouterInputsRequest? Body { get; init; }
}
