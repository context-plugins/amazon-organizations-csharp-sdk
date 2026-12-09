using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AwsServiceAccess;

/// <summary>
/// The inputs of the DisableAwsServiceAccess operation.
/// </summary>
public sealed record DisableAwsServiceAccessOperationRequest
{
    public required XAmzTargetAwsOrganizationsAwsServiceAccessApi XAmzTarget { get; init; }
}
