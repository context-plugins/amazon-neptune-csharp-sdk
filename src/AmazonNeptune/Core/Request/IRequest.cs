using System.Net.Http;

namespace AmazonNeptune.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
