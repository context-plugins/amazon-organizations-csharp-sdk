using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.DelegatedAdministratorApi;

/// <summary>
/// The inputs of the ListDelegatedAdministrators operation.
/// </summary>
public sealed record ListDelegatedAdministratorsOperationRequest
{
    public required XAmzTargetListDelegatedAdministrators XAmzTarget { get; init; }
}
