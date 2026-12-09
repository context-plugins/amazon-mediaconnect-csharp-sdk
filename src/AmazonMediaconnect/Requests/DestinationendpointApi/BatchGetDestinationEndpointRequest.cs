using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.DestinationendpointApi;

/// <summary>
/// The inputs of the BatchGetDestinationEndpoint operation.
/// </summary>
public sealed record BatchGetDestinationEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of one or more destination endpoints to retrieve. You can specify from 1 to 20 ARNs.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
