using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the UpdateResponsibilityTransfer operation.
/// </summary>
public sealed record UpdateResponsibilityTransferOperationRequest
{
    public required XAmzTargetUpdateResponsibilityTransfer XAmzTarget { get; init; }
}
