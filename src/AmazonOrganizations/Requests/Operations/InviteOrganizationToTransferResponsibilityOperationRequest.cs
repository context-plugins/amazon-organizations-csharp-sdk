using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the InviteOrganizationToTransferResponsibility operation.
/// </summary>
public sealed record InviteOrganizationToTransferResponsibilityOperationRequest
{
    public required XAmzTargetInviteOrganizationToTransferResponsibility XAmzTarget { get; init; }
}
