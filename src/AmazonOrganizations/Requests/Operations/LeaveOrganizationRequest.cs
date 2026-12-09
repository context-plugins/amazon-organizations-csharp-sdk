using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the LeaveOrganization operation.
/// </summary>
public sealed record LeaveOrganizationRequest
{
    public required XAmzTargetLeaveOrganization XAmzTarget { get; init; }
}
