using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Organizations;

/// <summary>
/// The inputs of the DeleteOrganization operation.
/// </summary>
public sealed record DeleteOrganizationRequest
{
    public required XAmzTargetDeleteOrganization XAmzTarget { get; init; }
}
