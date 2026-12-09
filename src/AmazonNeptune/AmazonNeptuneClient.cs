using System.Net.Http;
using AmazonNeptune.Api;
using AmazonNeptune.Core;
using AmazonNeptune.Core.Configuration;
using AmazonNeptune.Core.Logging;
using AmazonNeptune.Core.Models;

namespace AmazonNeptune;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Neptune. 3 operation(s).
/// </summary>
public sealed class AmazonNeptuneClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonNeptuneClient(HttpClient httpClient, AmazonNeptuneClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonNeptuneClient/2014-10-31 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2014-10-31"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_NEPTUNE_LOG"),
            "AmazonNeptuneClient",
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

    public AmazonNeptuneManagementApi AmazonNeptuneManagementApi =>
        field ??= new AmazonNeptuneManagementApi(_rawClient, _server, _auth);

    public DbClusterEndpointApi DbClusterEndpointApi => field ??= new DbClusterEndpointApi(_rawClient, _server, _auth);

    public DbClusterParameterGroupApi DbClusterParameterGroupApi =>
        field ??= new DbClusterParameterGroupApi(_rawClient, _server, _auth);

    public DbParameterGroupApi DbParameterGroupApi => field ??= new DbParameterGroupApi(_rawClient, _server, _auth);

    public EventSubscriptionApi EventSubscriptionApi => field ??= new EventSubscriptionApi(_rawClient, _server, _auth);

    public Exporttasks Exporttasks => field ??= new Exporttasks(_rawClient, _server, _auth);

    public OpenCypher OpenCypher => field ??= new OpenCypher(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Storage Storage => field ??= new Storage(_rawClient, _server, _auth);
}
