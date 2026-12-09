using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.OrganizationalUnitApi;

/// <summary>
/// The inputs of the UpdateOrganizationalUnit operation.
/// </summary>
public sealed record UpdateOrganizationalUnitOperationRequest
{
    public required XAmzTargetUpdateOrganizationalUnit XAmzTarget { get; init; }
}
