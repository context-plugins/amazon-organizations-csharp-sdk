using AmazonOrganizations.Core;
using AmazonOrganizations.Core.Authentication;
using AmazonOrganizations.Core.Authentication.ApiKey;

namespace AmazonOrganizations;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonOrganizationsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_ORGANIZATIONS_SIGV4"));
    }
}
