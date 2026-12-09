using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the TerminateResponsibilityTransfer operation.
/// </summary>
public sealed record TerminateResponsibilityTransferOperationRequest
{
    public required XAmzTargetTerminateResponsibilityTransfer XAmzTarget { get; init; }
}
