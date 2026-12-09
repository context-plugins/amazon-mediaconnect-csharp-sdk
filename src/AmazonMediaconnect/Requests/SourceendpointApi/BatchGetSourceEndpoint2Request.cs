using System.Collections.Generic;

namespace AmazonMediaconnect.Requests.SourceendpointApi;

/// <summary>
/// The inputs of the BatchGetSourceEndpoint2 operation.
/// </summary>
public sealed record BatchGetSourceEndpoint2Request
{
    /// <summary>
    /// The Amazon Resource Names (ARNs) of one or more source endpoints to retrieve. You can specify from 1 to 20 ARNs.
    /// </summary>
    public required IReadOnlyList<string> Arns { get; init; }
}
