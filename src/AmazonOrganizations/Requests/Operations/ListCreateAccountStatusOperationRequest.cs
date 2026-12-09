using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListCreateAccountStatus operation.
/// </summary>
public sealed record ListCreateAccountStatusOperationRequest
{
    public required XAmzTargetListCreateAccountStatus XAmzTarget { get; init; }
}
