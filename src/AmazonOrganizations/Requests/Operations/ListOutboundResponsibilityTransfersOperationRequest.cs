using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListOutboundResponsibilityTransfers operation.
/// </summary>
public sealed record ListOutboundResponsibilityTransfersOperationRequest
{
    public required XAmzTargetListOutboundResponsibilityTransfers XAmzTarget { get; init; }
}
