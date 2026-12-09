using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.DelegatedAdministratorApi;

/// <summary>
/// The inputs of the DeregisterDelegatedAdministrator operation.
/// </summary>
public sealed record DeregisterDelegatedAdministratorOperationRequest
{
    public required XAmzTargetAwsOrganizationsDelegatedAdministratorApi XAmzTarget { get; init; }
}
