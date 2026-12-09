using AmazonNeptune.Core;
using AmazonNeptune.Core.Authentication;
using AmazonNeptune.Core.Authentication.ApiKey;

namespace AmazonNeptune;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }
    public IAuthScheme Sigv4NeptuneGraph { get; }

    public AuthSchemes(AmazonNeptuneClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_NEPTUNE_SIGV4"));
        Sigv4NeptuneGraph =
            ApiKeyHeaderScheme.Create(
                "Sigv4NeptuneGraph",
                "Authorization",
                options.Sigv4NeptuneGraphProvider,
                options.Sigv4NeptuneGraph ?? EnvironmentVariables.Get("AMAZON_NEPTUNE_SIGV4_NEPTUNE_GRAPH"));
    }
}
