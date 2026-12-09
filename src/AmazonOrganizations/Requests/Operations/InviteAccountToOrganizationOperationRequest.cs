using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the InviteAccountToOrganization operation.
/// </summary>
public sealed record InviteAccountToOrganizationOperationRequest
{
    public required XAmzTargetInviteAccountToOrganization XAmzTarget { get; init; }
}
