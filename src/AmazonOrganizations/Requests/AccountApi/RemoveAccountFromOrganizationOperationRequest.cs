using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AccountApi;

/// <summary>
/// The inputs of the RemoveAccountFromOrganization operation.
/// </summary>
public sealed record RemoveAccountFromOrganizationOperationRequest
{
    public required XAmzTargetRemoveAccountFromOrganization XAmzTarget { get; init; }
}
