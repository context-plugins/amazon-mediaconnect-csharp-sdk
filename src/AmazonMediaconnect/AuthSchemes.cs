using AmazonMediaconnect.Core;
using AmazonMediaconnect.Core.Authentication;
using AmazonMediaconnect.Core.Authentication.ApiKey;

namespace AmazonMediaconnect;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonMediaconnectClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MEDIACONNECT_SIGV4"));
    }
}
