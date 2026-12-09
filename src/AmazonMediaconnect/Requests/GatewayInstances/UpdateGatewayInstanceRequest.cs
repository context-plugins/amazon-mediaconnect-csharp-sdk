using AmazonMediaconnect.Models;

namespace AmazonMediaconnect.Requests.GatewayInstances;

/// <summary>
/// The inputs of the UpdateGatewayInstance operation.
/// </summary>
public sealed record UpdateGatewayInstanceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway instance that you want to update.
    /// </summary>
    public required string GatewayInstanceArn { get; init; }

    public V1GatewayInstancesRequest? Body { get; init; }
}
