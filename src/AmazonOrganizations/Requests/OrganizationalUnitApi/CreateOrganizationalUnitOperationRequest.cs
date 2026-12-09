using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.OrganizationalUnitApi;

/// <summary>
/// The inputs of the CreateOrganizationalUnit operation.
/// </summary>
public sealed record CreateOrganizationalUnitOperationRequest
{
    public required XAmzTargetAwsOrganizationsOrganizationalUnitApi XAmzTarget { get; init; }
}
