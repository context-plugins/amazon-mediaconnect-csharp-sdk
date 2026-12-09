using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Flows;

/// <summary>
/// The inputs of the GrantFlowEntitlements2 operation.
/// </summary>
public sealed record GrantFlowEntitlements2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to grant entitlements on.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsEntitlementsRequest? Body { get; init; }
}
