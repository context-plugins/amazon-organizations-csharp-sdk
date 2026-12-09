using System.Net.Http;
using AmazonOrganizations.Api;
using AmazonOrganizations.Core;
using AmazonOrganizations.Core.Configuration;
using AmazonOrganizations.Core.Logging;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Organizations. 6 operation(s).
/// </summary>
public sealed class AmazonOrganizationsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonOrganizationsClient(HttpClient httpClient, AmazonOrganizationsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonOrganizationsClient/2016-11-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2016-11-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_ORGANIZATIONS_LOG"),
            "AmazonOrganizationsClient",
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

    public AccountApi AccountApi => field ??= new AccountApi(_rawClient, _server, _auth);

    public AwsServiceAccess AwsServiceAccess => field ??= new AwsServiceAccess(_rawClient, _server, _auth);

    public DelegatedAdministratorApi DelegatedAdministratorApi =>
        field ??= new DelegatedAdministratorApi(_rawClient, _server, _auth);

    public HandshakeApi HandshakeApi => field ??= new HandshakeApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public OrganizationalUnitApi OrganizationalUnitApi =>
        field ??= new OrganizationalUnitApi(_rawClient, _server, _auth);

    public Organizations Organizations => field ??= new Organizations(_rawClient, _server, _auth);

    public PolicyApi PolicyApi => field ??= new PolicyApi(_rawClient, _server, _auth);

    public ResourcePolicyApi ResourcePolicyApi => field ??= new ResourcePolicyApi(_rawClient, _server, _auth);
}
