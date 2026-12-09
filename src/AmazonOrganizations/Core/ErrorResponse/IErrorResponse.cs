using System.Threading;
using System.Threading.Tasks;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
