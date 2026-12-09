using System.Net.Http;
using AmazonMediaconnect.Api;
using AmazonMediaconnect.Core;
using AmazonMediaconnect.Core.Configuration;
using AmazonMediaconnect.Core.Logging;
using AmazonMediaconnect.Core.Models;

namespace AmazonMediaconnect;

/// <summary>
/// Generated from AWS's published Smithy model for AWS MediaConnect. 12 operation(s).
/// </summary>
public sealed class AmazonMediaconnectClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonMediaconnectClient(HttpClient httpClient, AmazonMediaconnectClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonMediaconnectClient/2018-11-14 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-11-14"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MEDIACONNECT_LOG"),
            "AmazonMediaconnectClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Bridges Bridges => field ??= new Bridges(_rawClient, _server, _auth);

    public DestinationendpointApi DestinationendpointApi =>
        field ??= new DestinationendpointApi(_rawClient, _server, _auth);

    public Entitlements Entitlements => field ??= new Entitlements(_rawClient, _server, _auth);

    public Flows Flows => field ??= new Flows(_rawClient, _server, _auth);

    public GatewayInstances GatewayInstances => field ??= new GatewayInstances(_rawClient, _server, _auth);

    public Gateways Gateways => field ??= new Gateways(_rawClient, _server, _auth);

    public Mediastreams Mediastreams => field ??= new Mediastreams(_rawClient, _server, _auth);

    public Offerings Offerings => field ??= new Offerings(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Outputs Outputs => field ??= new Outputs(_rawClient, _server, _auth);

    public Reservations Reservations => field ??= new Reservations(_rawClient, _server, _auth);

    public RouterinputApi RouterinputApi => field ??= new RouterinputApi(_rawClient, _server, _auth);

    public RouternetworkinterfaceApi RouternetworkinterfaceApi =>
        field ??= new RouternetworkinterfaceApi(_rawClient, _server, _auth);

    public RouteroutputApi RouteroutputApi => field ??= new RouteroutputApi(_rawClient, _server, _auth);

    public SourceApi SourceApi => field ??= new SourceApi(_rawClient, _server, _auth);

    public SourceendpointApi SourceendpointApi => field ??= new SourceendpointApi(_rawClient, _server, _auth);

    public Sources Sources => field ??= new Sources(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
