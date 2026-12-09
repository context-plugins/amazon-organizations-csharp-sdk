using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AwsServiceAccess;

/// <summary>
/// The inputs of the ListAwsServiceAccessForOrganization operation.
/// </summary>
public sealed record ListAwsServiceAccessForOrganizationOperationRequest
{
    public required XAmzTargetListAwsServiceAccessForOrganization XAmzTarget { get; init; }
}
