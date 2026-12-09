namespace AmazonMediaconnect.Requests.RouternetworkinterfaceApi;

/// <summary>
/// The inputs of the GetRouterNetworkInterface operation.
/// </summary>
public sealed record GetRouterNetworkInterfaceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the router network interface that you want to retrieve information about.
    /// </summary>
    public required string Arn { get; init; }
}
