using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.OrganizationalUnitApi;

/// <summary>
/// The inputs of the DeleteOrganizationalUnit operation.
/// </summary>
public sealed record DeleteOrganizationalUnitOperationRequest
{
    public required XAmzTargetDeleteOrganizationalUnit XAmzTarget { get; init; }
}
