using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Organizations;

/// <summary>
/// The inputs of the CreateOrganization operation.
/// </summary>
public sealed record CreateOrganizationOperationRequest
{
    public required XAmzTargetAwsOrganizationsOrganizationsApi XAmzTarget { get; init; }
}
