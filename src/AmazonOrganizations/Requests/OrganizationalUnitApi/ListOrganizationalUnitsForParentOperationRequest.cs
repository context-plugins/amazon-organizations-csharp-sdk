using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.OrganizationalUnitApi;

/// <summary>
/// The inputs of the ListOrganizationalUnitsForParent operation.
/// </summary>
public sealed record ListOrganizationalUnitsForParentOperationRequest
{
    public required XAmzTargetListOrganizationalUnitsForParent XAmzTarget { get; init; }
}
