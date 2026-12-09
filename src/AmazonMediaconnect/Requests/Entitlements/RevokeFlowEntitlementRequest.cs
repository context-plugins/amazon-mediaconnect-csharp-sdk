namespace AmazonMediaconnect.Requests.Entitlements;

/// <summary>
/// The inputs of the RevokeFlowEntitlement operation.
/// </summary>
public sealed record RevokeFlowEntitlementRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the entitlement that you want to revoke.
    /// </summary>
    public required string EntitlementArn { get; init; }

    /// <summary>
    /// The flow that you want to revoke an entitlement from.
    /// </summary>
    public required string FlowArn { get; init; }
}
