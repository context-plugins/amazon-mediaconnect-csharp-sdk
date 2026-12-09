namespace AmazonMediaconnect.Requests.GatewayInstances;

/// <summary>
/// The inputs of the DeregisterGatewayInstance operation.
/// </summary>
public sealed record DeregisterGatewayInstanceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway that contains the instance that you want to deregister.
    /// </summary>
    public required string GatewayInstanceArn { get; init; }

    /// <summary>
    /// Force the deregistration of an instance. Force will deregister an instance, even if there are bridges running on it.
    /// </summary>
    public bool? Force { get; init; }
}
