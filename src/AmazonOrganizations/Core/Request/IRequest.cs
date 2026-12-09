using System.Net.Http;

namespace AmazonOrganizations.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
