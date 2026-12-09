using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AwsServiceAccess;

/// <summary>
/// The inputs of the EnableAwsServiceAccess operation.
/// </summary>
public sealed record EnableAwsServiceAccessOperationRequest
{
    public required XAmzTargetEnableAwsServiceAccess XAmzTarget { get; init; }
}
