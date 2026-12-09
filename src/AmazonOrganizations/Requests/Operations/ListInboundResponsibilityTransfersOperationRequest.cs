using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListInboundResponsibilityTransfers operation.
/// </summary>
public sealed record ListInboundResponsibilityTransfersOperationRequest
{
    public required XAmzTargetListInboundResponsibilityTransfers XAmzTarget { get; init; }
}
