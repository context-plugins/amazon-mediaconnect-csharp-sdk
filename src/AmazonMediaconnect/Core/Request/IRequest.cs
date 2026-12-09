using System.Net.Http;

namespace AmazonMediaconnect.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
