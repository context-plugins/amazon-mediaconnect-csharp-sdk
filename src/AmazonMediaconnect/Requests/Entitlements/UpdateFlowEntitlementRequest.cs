using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.Entitlements;

/// <summary>
/// The inputs of the UpdateFlowEntitlement operation.
/// </summary>
public sealed record UpdateFlowEntitlementRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the entitlement that you want to update.
    /// </summary>
    public required string EntitlementArn { get; init; }

    /// <summary>
    /// The ARN of the flow that is associated with the entitlement that you want to update.
    /// </summary>
    public required string FlowArn { get; init; }

    public V1FlowsEntitlementsRequestUpdateFlowEntitlement? Body { get; init; }
}
