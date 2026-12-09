using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.DelegatedAdministratorApi;

/// <summary>
/// The inputs of the RegisterDelegatedAdministrator operation.
/// </summary>
public sealed record RegisterDelegatedAdministratorOperationRequest
{
    public required XAmzTargetRegisterDelegatedAdministrator XAmzTarget { get; init; }
}
