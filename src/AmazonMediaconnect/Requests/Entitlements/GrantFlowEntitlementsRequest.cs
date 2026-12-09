using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Entitlements;

/// <summary>
/// The inputs of the GrantFlowEntitlements operation.
/// </summary>
public sealed record GrantFlowEntitlementsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to grant entitlements on.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsEntitlementsRequest? Body { get; init; }
}
